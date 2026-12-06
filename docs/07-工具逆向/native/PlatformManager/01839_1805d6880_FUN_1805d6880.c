
undefined8 FUN_1805d6880(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 uVar10;
  longlong lStack_30;
  longlong *plStack_28;
  
  uVar10 = 0xfffffffffffffffe;
  if (param_2[1] == 0) {
    uVar10 = 0xe0000001;
  }
  else {
    puVar3 = (undefined8 *)*param_2;
    for (puVar4 = (undefined8 *)*puVar3; puVar4 != puVar3; puVar4 = (undefined8 *)*puVar4) {
      FUN_1805d6520(param_1,&lStack_30,*(undefined4 *)(puVar4 + 2));
      if (lStack_30 == 0) {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar8 = FUN_18057a310();
          FUN_18057a4b0(uVar8,4,&UNK_1807d5b48,&UNK_1807d5b68,0x4d1,*(undefined4 *)(puVar4 + 2),
                        uVar10);
        }
      }
      else {
        lVar5 = *param_3;
        lVar9 = FUN_1805a39d0();
        if (param_3[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar5 + 8) = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
      }
      plVar6 = plStack_28;
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_28 + 8))();
          }
        }
      }
    }
    uVar10 = 0;
  }
  return uVar10;
}

