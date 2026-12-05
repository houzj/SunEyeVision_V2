
undefined8 FUN_18069a5e0(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  longlong lStack_30;
  longlong *plStack_28;
  
  uVar9 = 0xfffffffffffffffe;
  plVar7 = *(longlong **)*param_2;
  if (plVar7 != (longlong *)*param_2) {
    do {
      uVar8 = FUN_1806985d0(param_1,&lStack_30,(int)plVar7[2]);
      if (lStack_30 == 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          FUN_18057a4b0(0x180879360,4,&UNK_1807e9ea0,&UNK_1807e9ed0,0x24d,(int)plVar7[2],uVar9);
        }
      }
      else {
        lVar3 = *param_3;
        lVar6 = FUN_1805a39d0(uVar8,lVar3,*(undefined8 *)(lVar3 + 8),&lStack_30);
        if (param_3[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          return 0;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar6;
        **(longlong **)(lVar6 + 8) = lVar6;
      }
      plVar4 = plStack_28;
      if (plStack_28 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_28 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_28)(plStack_28);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_28 + 8))();
          }
        }
      }
      plVar7 = (longlong *)*plVar7;
    } while (plVar7 != (longlong *)*param_2);
  }
  return 0;
}

