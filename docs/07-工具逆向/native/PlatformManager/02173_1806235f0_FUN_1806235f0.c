
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806235f0(undefined8 param_1,longlong *param_2,longlong param_3,ulonglong param_4,
                  ulonglong *param_5)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  undefined1 auStack_478 [32];
  undefined4 uStack_458;
  ulonglong uStack_450;
  ulonglong uStack_448;
  char acStack_438 [1024];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_478;
  lVar1 = *param_2;
  uVar7 = 0xffffffffffffffff;
  lVar4 = param_2[1] - lVar1 >> 5;
  if (lVar4 == 2) {
code_r0x00018062365c:
    puVar6 = (undefined8 *)(*param_2 + 0x20);
    if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
      puVar6 = (undefined8 *)*puVar6;
    }
    atoi(puVar6);
    acStack_438[0] = '\0';
    func_0x000180746610(acStack_438 + 1,0,0x3ff);
    iVar3 = FUN_18058b990();
    lVar1 = -1;
    do {
      lVar4 = lVar1;
      lVar1 = lVar4 + 1;
    } while (acStack_438[lVar4 + 1] != '\0');
    *param_5 = lVar4 + 2U;
    if (param_4 < lVar4 + 2U) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_448 = *param_5;
        uStack_458 = 0x1236;
        uStack_450 = param_4;
        FUN_18057a4b0(uVar5,4,&UNK_1807e0950,&UNK_1807e0878);
      }
      goto code_r0x0001806237d4;
    }
    _snprintf(param_3,param_4 - 1,&UNK_1807cb88c,acStack_438);
    if (iVar3 != 0) goto code_r0x000180623771;
  }
  else {
    if (lVar4 == 3) {
      puVar6 = (undefined8 *)(lVar1 + 0x40);
      if (0xf < *(ulonglong *)(lVar1 + 0x58)) {
        puVar6 = (undefined8 *)*puVar6;
      }
      atoi(puVar6);
      goto code_r0x00018062365c;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar1 = param_2[1];
      lVar4 = *param_2;
      uVar5 = FUN_18057a310();
      uStack_458 = 0x1229;
      uStack_450 = lVar1 - lVar4 >> 5;
      FUN_18057a4b0(uVar5,4,&UNK_1807e0838,&UNK_1807e0878);
    }
    iVar3 = -0x1ffffef7;
code_r0x000180623771:
    _snprintf(param_3,param_4 - 1,&UNK_1807d7c04,iVar3);
  }
  do {
    uVar7 = uVar7 + 1;
  } while (*(char *)(param_3 + uVar7) != '\0');
  *param_5 = uVar7;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_458 = 0x1241;
    FUN_18057a4b0(uVar5,2,&UNK_1807e0928,&UNK_1807e0878);
  }
code_r0x0001806237d4:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_478);
  return;
}

