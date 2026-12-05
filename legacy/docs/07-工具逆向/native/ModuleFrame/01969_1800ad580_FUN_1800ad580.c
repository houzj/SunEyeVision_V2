
/* WARNING: Removing unreachable block (ram,0x0001800ad5e4) */
/* WARNING: Removing unreachable block (ram,0x0001800ad5ea) */
/* WARNING: Removing unreachable block (ram,0x0001800ad5f8) */
/* WARNING: Removing unreachable block (ram,0x0001800ad684) */
/* WARNING: Removing unreachable block (ram,0x0001800ad68a) */
/* WARNING: Removing unreachable block (ram,0x0001800ad698) */

void FUN_1800ad580(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong local_38;
  longlong lStack_30;
  longlong local_28;
  longlong lStack_20;
  
  plVar2 = (longlong *)**(longlong **)(param_1 + 0x170);
  if (plVar2 != *(longlong **)(param_1 + 0x170)) {
    do {
      plVar1 = (longlong *)**(longlong **)(param_1 + 400);
      if (plVar1 != *(longlong **)(param_1 + 400)) {
        do {
          lStack_30 = plVar1[3];
          local_38 = plVar1[2];
          if (lStack_30 != 0) {
            LOCK();
            *(int *)(lStack_30 + 8) = *(int *)(lStack_30 + 8) + 1;
            UNLOCK();
          }
          FUN_18001e110(plVar2[2],&local_38);
          plVar1 = (longlong *)*plVar1;
        } while (plVar1 != (longlong *)*(longlong *)(param_1 + 400));
      }
      plVar2 = (longlong *)*plVar2;
    } while (plVar2 != (longlong *)*(longlong *)(param_1 + 0x170));
  }
  plVar2 = (longlong *)**(longlong **)(param_1 + 0x1a0);
  if (plVar2 != *(longlong **)(param_1 + 0x1a0)) {
    do {
      plVar1 = (longlong *)**(longlong **)(param_1 + 0x180);
      if (plVar1 != *(longlong **)(param_1 + 0x180)) {
        do {
          lStack_20 = plVar1[3];
          local_28 = plVar1[2];
          if (lStack_20 != 0) {
            LOCK();
            *(int *)(lStack_20 + 8) = *(int *)(lStack_20 + 8) + 1;
            UNLOCK();
          }
          FUN_18001e110(plVar2[2],&local_28);
          plVar1 = (longlong *)*plVar1;
        } while (plVar1 != (longlong *)*(longlong *)(param_1 + 0x180));
      }
      plVar2 = (longlong *)*plVar2;
    } while (plVar2 != (longlong *)*(longlong *)(param_1 + 0x1a0));
  }
  return;
}

