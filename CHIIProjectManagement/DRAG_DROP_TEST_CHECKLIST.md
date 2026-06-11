# ? Drag & Drop Testing Checklist

## ?? Quick Test (2 minutes)

### Basic Functionality
- [ ] Cards show grab cursor on hover
- [ ] Can drag a card from "To Do" column
- [ ] Column highlights when dragging over it
- [ ] Card drops into target column
- [ ] Toast notification appears (success message)
- [ ] Badge count updates in both columns

## ?? Comprehensive Testing (10 minutes)

### Visual Feedback
- [ ] **Hover**: Card lifts with shadow, title turns red
- [ ] **Grab**: Cursor changes to "grabbing" hand
- [ ] **Dragging**: Card becomes semi-transparent and rotates slightly
- [ ] **Drop Zone**: Column shows dashed red border when hovering
- [ ] **Success**: Green toast appears in top-right
- [ ] **Error**: Red toast appears if something fails

### Status Transitions
- [ ] **To Do ? In Progress**
  - Card moves successfully
  - Status in database updates
  - ActualStartDate is set
- [ ] **In Progress ? Done**
  - Card moves successfully
  - Status in database updates
  - ActualEndDate is set
- [ ] **Done ? In Progress**
  - Card moves successfully
  - Can move backwards if needed
- [ ] **To Do ? Done**
  - Can skip "In Progress" status
- [ ] **Same Column Drop**
  - Nothing happens (no unnecessary API call)

### Edge Cases
- [ ] **Empty Column**: Can drop into empty column
- [ ] **Multiple Cards**: All cards remain draggable
- [ ] **Rapid Dragging**: Multiple quick drags work correctly
- [ ] **Network Error**: Error toast appears if API fails
- [ ] **Invalid Story**: Error shown if story ID is invalid

### UI Updates
- [ ] **Badge Counts**:
  - Source column count decreases
  - Target column count increases
  - Numbers match actual cards
- [ ] **Card Position**: Card appears at top of new column
- [ ] **Visual State**: No visual glitches during transition
- [ ] **Click Navigation**: Can still click card to view details

### Data Persistence
- [ ] **Refresh Page**: Status persists after refresh
- [ ] **View Details**: Status shows correctly in details view
- [ ] **Timestamps**: 
  - Check ActualStartDate when moved to "In Progress"
  - Check ActualEndDate when moved to "Done"
- [ ] **Modified Info**: ModifiedDate and ModifiedBy are updated

## ?? Browser Compatibility

### Desktop Browsers
- [ ] **Chrome** (latest)
- [ ] **Firefox** (latest)
- [ ] **Edge** (latest)
- [ ] **Safari** (latest, if available)

### Responsive Design
- [ ] **Full Screen** (1920x1080): Works perfectly
- [ ] **Laptop** (1366x768): All columns visible
- [ ] **Tablet** (768px): Columns might stack, but drag still works
- [ ] **Mobile** (< 768px): May need touch event handling (future enhancement)

## ?? Known Issues to Watch For

### Common Problems
- [ ] **Cards stick when dragging**: Check z-index values
- [ ] **Drop doesn't trigger**: Verify drop-zone has data-status attribute
- [ ] **Toast doesn't appear**: Check Bootstrap Toast is loaded
- [ ] **Badge doesn't update**: Verify selector in updateStatusCounts()
- [ ] **Click navigation broken**: Ensure onclick event is not prevented

### Browser Console Checks
- [ ] No JavaScript errors
- [ ] No 404 or 500 API errors
- [ ] Console logs show drag events (if enabled)
- [ ] Network tab shows successful POST to UpdateStatus

## ?? Performance Testing

### Speed Tests
- [ ] **Drag Response**: < 1ms to start drag
- [ ] **API Call**: < 300ms round trip
- [ ] **DOM Update**: < 5ms to move card
- [ ] **Animation**: Smooth 300ms transition
- [ ] **Total**: Complete operation < 500ms

### Load Testing
- [ ] **10 Cards**: Smooth dragging
- [ ] **50 Cards**: Still responsive
- [ ] **100+ Cards**: May need pagination/virtualization (future)

## ?? Security Testing

### Authorization
- [ ] Only authenticated users can drag
- [ ] UpdateStatus endpoint requires login
- [ ] Can only update own project's stories (if permissions implemented)
- [ ] Anti-forgery token validated (if CSRF protection enabled)

### Data Validation
- [ ] Invalid story ID returns error
- [ ] Invalid status value rejected
- [ ] Null/empty status handled
- [ ] Malformed JSON handled gracefully

## ? Accessibility Testing

### Keyboard Navigation (Future Enhancement)
- [ ] Cards focusable with Tab
- [ ] Can drag with keyboard (future)
- [ ] Screen reader announces status change (future)
- [ ] Focus indicators visible

### Visual Accessibility
- [ ] Color contrast meets WCAG AA
- [ ] Not relying solely on color for status
- [ ] Visual feedback is clear
- [ ] Text remains readable during drag

## ?? Mobile Testing (Future Enhancement)

### Touch Events
- [ ] Long press to initiate drag
- [ ] Touch and drag works smoothly
- [ ] Haptic feedback on pick up
- [ ] Visual feedback matches desktop
- [ ] Drop zones responsive to touch

## ?? Visual Regression Testing

### Before vs After
- [ ] Card styling unchanged
- [ ] Column layout intact
- [ ] Badges visible and correct
- [ ] Colors match brand guidelines
- [ ] Hover effects preserved

### Animation Quality
- [ ] No jank or stutter
- [ ] Smooth transitions
- [ ] No layout shifts
- [ ] Proper z-index layering

## ?? Integration Testing

### With Other Features
- [ ] **Edit Button**: Still works while card is draggable
- [ ] **Delete Button**: Still works while card is draggable
- [ ] **Click to Details**: Works after drag is enabled
- [ ] **Column Filtering**: Drag works with filtered views
- [ ] **Project Switching**: Drag works across different projects

### Database Operations
- [ ] Status saved correctly
- [ ] Timestamps saved
- [ ] ModifiedBy saved
- [ ] No duplicate entries
- [ ] Transaction rollback on error

## ?? Monitoring

### Production Checklist
- [ ] Log successful status changes
- [ ] Log API errors
- [ ] Track drag-drop usage metrics
- [ ] Monitor API response times
- [ ] Alert on high error rates

## ?? User Acceptance Testing

### User Feedback
- [ ] Feature is intuitive
- [ ] Visual feedback is clear
- [ ] Drag feels natural
- [ ] Toast messages are helpful
- [ ] No confusion about how to use

### Documentation
- [ ] Users understand drag-drop is available
- [ ] Help text provided (if needed)
- [ ] Known limitations communicated
- [ ] Mobile experience explained

## ?? Go-Live Checklist

### Final Pre-Release
- [ ] All critical tests passed
- [ ] Performance acceptable
- [ ] No console errors
- [ ] Cross-browser tested
- [ ] Documentation complete
- [ ] Stakeholder approval
- [ ] Rollback plan ready

### Post-Release Monitoring
- [ ] Monitor error logs
- [ ] Check user feedback
- [ ] Watch performance metrics
- [ ] Track feature usage
- [ ] Plan improvements

## ?? Test Results Template

```markdown
## Test Session: [Date]
**Tester**: [Name]
**Browser**: [Chrome/Firefox/etc] [Version]
**Screen**: [Resolution]

### Results
- ? Pass: [Feature]
- ? Fail: [Feature] - [Issue Description]
- ??  Warning: [Feature] - [Minor Issue]

### Issues Found
1. [Issue Description]
   - Severity: Critical/High/Medium/Low
   - Steps to Reproduce: ...
   - Expected: ...
   - Actual: ...

### Notes
[Any additional observations]
```

## ?? Test Priority

### P0 (Critical - Must Pass)
1. Cards drag between columns
2. Status updates in database
3. No JavaScript errors
4. Cards remain clickable

### P1 (High - Should Pass)
1. Visual feedback works
2. Toast notifications appear
3. Badge counts update
4. Error handling works

### P2 (Medium - Nice to Have)
1. Smooth animations
2. Performance optimized
3. All browsers supported
4. Accessibility features

### P3 (Low - Future Enhancement)
1. Mobile touch support
2. Keyboard navigation
3. Advanced animations
4. Analytics tracking

---

## ?? Sign-off

```
Feature: Drag & Drop Kanban Board
Status: [? Ready | ?? Issues Found | ? Blocked]

Tested By: ________________
Date: ________________
Approved By: ________________
Date: ________________

Notes:
_________________________________
_________________________________
_________________________________
```

---

**Happy Testing!** ???

Remember: The goal is not just to make it work, but to make it work **perfectly** for your users! ??
