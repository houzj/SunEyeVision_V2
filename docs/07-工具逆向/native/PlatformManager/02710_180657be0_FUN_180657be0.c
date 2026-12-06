
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180657be0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  code *pcVar3;
  longlong lVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_298 [32];
  longlong lStack_278;
  undefined4 uStack_270;
  undefined8 *puStack_268;
  longlong alStack_258 [4];
  char acStack_238 [512];
  ulonglong uStack_38;
  
  alStack_258[1] = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_298;
  lVar2 = param_1 + 0x1d8;
  alStack_258[2] = lVar2;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  alStack_258[0] = 0;
  iVar7 = FUN_180656230(param_1,param_2,alStack_258);
  if (iVar7 == 0) {
    acStack_238[0] = '\0';
    func_0x000180746610(acStack_238 + 1,0,0x1ff);
    FUN_180577de0(param_3,&UNK_1807d7da4,3);
    lVar5 = alStack_258[0];
    if (*(longlong *)(alStack_258[0] + 0x38) != 0) {
      plVar9 = (longlong *)**(longlong **)(alStack_258[0] + 0x30);
      if (plVar9 != *(longlong **)(alStack_258[0] + 0x30)) {
        do {
          lStack_278 = (longlong)(plVar9 + 3);
          if (0xf < (ulonglong)plVar9[6]) {
            lStack_278 = *(longlong *)lStack_278;
          }
          _snprintf(acStack_238,0x1ff,&UNK_1807e5660,(int)plVar9[2]);
          lVar11 = 0;
          if (acStack_238[0] != '\0') {
            lVar10 = -1;
            do {
              lVar4 = lVar10 + 1;
              lVar11 = lVar10 + 1;
              lVar10 = lVar10 + 1;
            } while (acStack_238[lVar4] != '\0');
          }
          FUN_180581e20(param_3,acStack_238,lVar11);
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != (longlong *)*(longlong *)(lVar5 + 0x30));
      }
      uVar1 = param_3[2] - 1;
      if ((ulonglong)param_3[2] <= uVar1) {
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      *(undefined1 *)((longlong)param_3 + uVar1) = 0;
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar8 = FUN_18057a310();
      uStack_270 = *(undefined4 *)(param_1 + 0x50);
      lStack_278 = CONCAT44(lStack_278._4_4_,0x425);
      puStack_268 = param_2;
      FUN_18057a4b0(uVar8,4,&UNK_1807e52a8,&UNK_1807e5630);
    }
  }
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_298);
  return;
}

