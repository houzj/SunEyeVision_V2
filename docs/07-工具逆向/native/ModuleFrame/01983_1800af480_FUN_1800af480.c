
/* WARNING: Removing unreachable block (ram,0x0001800af542) */
/* WARNING: Removing unreachable block (ram,0x0001800af548) */
/* WARNING: Removing unreachable block (ram,0x0001800af556) */
/* WARNING: Removing unreachable block (ram,0x0001800af622) */
/* WARNING: Removing unreachable block (ram,0x0001800af628) */
/* WARNING: Removing unreachable block (ram,0x0001800af636) */

void FUN_1800af480(longlong param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  bool bVar7;
  longlong *plVar8;
  longlong local_38;
  longlong lStack_30;
  undefined8 local_28;
  longlong lStack_20;
  
  plVar8 = *(longlong **)*param_2;
  if (plVar8 != (longlong *)*param_2) {
    do {
      plVar3 = (longlong *)plVar8[3];
      lVar4 = plVar8[2];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
        UNLOCK();
      }
      bVar7 = false;
      puVar5 = *(undefined8 **)(*(longlong *)(param_1 + 8) + 0x48);
      for (puVar6 = (undefined8 *)*puVar5; puVar6 != puVar5; puVar6 = (undefined8 *)*puVar6) {
        if (puVar6[2] == lVar4) {
          bVar7 = true;
          break;
        }
      }
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (!bVar7) {
        lStack_30 = plVar8[3];
        local_38 = plVar8[2];
        if (lStack_30 != 0) {
          LOCK();
          *(int *)(lStack_30 + 8) = *(int *)(lStack_30 + 8) + 1;
          UNLOCK();
        }
        FUN_18001dfd0(*(undefined8 *)(param_1 + 8),&local_38);
      }
      plVar8 = (longlong *)*plVar8;
    } while (plVar8 != (longlong *)*param_2);
  }
  plVar8 = *(longlong **)*param_3;
  if (plVar8 != (longlong *)*param_3) {
    do {
      plVar3 = *(longlong **)(param_1 + 0x20);
      lVar4 = *(longlong *)(param_1 + 0x18);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
        UNLOCK();
      }
      bVar7 = false;
      for (puVar5 = (undefined8 *)**(undefined8 **)(plVar8[2] + 0x48);
          puVar5 != *(undefined8 **)(plVar8[2] + 0x48); puVar5 = (undefined8 *)*puVar5) {
        if (puVar5[2] == lVar4) {
          bVar7 = true;
          break;
        }
      }
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (!bVar7) {
        lStack_20 = *(longlong *)(param_1 + 0x20);
        local_28 = *(undefined8 *)(param_1 + 0x18);
        if (lStack_20 != 0) {
          LOCK();
          *(int *)(lStack_20 + 8) = *(int *)(lStack_20 + 8) + 1;
          UNLOCK();
        }
        FUN_18001dfd0(plVar8[2],&local_28);
      }
      plVar8 = (longlong *)*plVar8;
    } while (plVar8 != (longlong *)*param_3);
  }
  return;
}

