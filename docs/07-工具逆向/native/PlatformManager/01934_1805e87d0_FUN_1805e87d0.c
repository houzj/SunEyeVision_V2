
ulonglong FUN_1805e87d0(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  code *pcVar3;
  char cVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong *plVar11;
  longlong *plStack_40;
  ulonglong uStack_38;
  
  if (param_2[1] == 0) {
    uVar6 = 0;
  }
  else {
    cVar4 = FUN_18057a5b0(2);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,2,&UNK_1807d9a18,&UNK_1807d9a50,0x197b);
    }
    uVar10 = 0;
    uStack_38 = 0;
    plVar8 = (longlong *)FUN_1805a1950(&plStack_40,0,0);
    plVar11 = *(longlong **)*param_2;
    uVar6 = uVar10;
    plStack_40 = plVar8;
    if (plVar11 != (longlong *)*param_2) {
      do {
        lVar9 = FUN_1805a2d50(&plStack_40,plVar8,plVar8[1],plVar11 + 2);
        if (uVar10 == 0x555555555555554) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar3 = (code *)swi(3);
          uVar10 = (*pcVar3)();
          return uVar10;
        }
        uStack_38 = uVar10 + 1;
        plVar8[1] = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
        uVar10 = uStack_38;
        if (uStack_38 == 1000) {
          uVar5 = FUN_1805e9e50(param_1,&plStack_40);
          plVar8 = plStack_40;
          uVar6 = (ulonglong)uVar5;
          if (uVar5 != 0) {
            cVar4 = FUN_18057a5b0(4);
            plVar8 = plStack_40;
            if (cVar4 != '\0') {
              uVar7 = FUN_18057a310();
              FUN_18057a4b0(uVar7,4,&UNK_1807d99d8,&UNK_1807d9a50,0x1988,uVar5);
              plVar8 = plStack_40;
            }
            goto code_r0x0001805e8a46;
          }
          plVar1 = (longlong *)*plStack_40;
          *plStack_40 = (longlong)plStack_40;
          plStack_40[1] = (longlong)plStack_40;
          uStack_38 = 0;
          while (uVar10 = 0, plVar1 != plVar8) {
            plVar2 = (longlong *)*plVar1;
            if (0xf < (ulonglong)plVar1[5]) {
              __3_YAXPEAX_Z(plVar1[2]);
            }
            plVar1[5] = 0xf;
            plVar1[4] = 0;
            *(undefined1 *)(plVar1 + 2) = 0;
            __3_YAXPEAX_Z(plVar1);
            plVar1 = plVar2;
          }
        }
        plVar11 = (longlong *)*plVar11;
      } while (plVar11 != (longlong *)*param_2);
      if (uVar10 != 0) {
        uVar5 = FUN_1805e9e50(param_1,&plStack_40);
        uVar6 = (ulonglong)uVar5;
        plVar8 = plStack_40;
      }
    }
    cVar4 = FUN_18057a5b0(2);
    if (cVar4 != '\0') {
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
      FUN_18057a4b0(0x180879360,2,&UNK_1807d9998,&UNK_1807d9a50,0x1994,(int)uVar6);
    }
code_r0x0001805e8a46:
    plVar11 = (longlong *)*plVar8;
    *plVar8 = (longlong)plVar8;
    plVar8[1] = (longlong)plVar8;
    while (plVar11 != plVar8) {
      plVar1 = (longlong *)*plVar11;
      if (0xf < (ulonglong)plVar11[5]) {
        __3_YAXPEAX_Z(plVar11[2]);
      }
      plVar11[5] = 0xf;
      plVar11[4] = 0;
      *(undefined1 *)(plVar11 + 2) = 0;
      __3_YAXPEAX_Z(plVar11);
      plVar11 = plVar1;
    }
    __3_YAXPEAX_Z(plVar8);
  }
  return uVar6;
}

