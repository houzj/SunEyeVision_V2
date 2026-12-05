
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180656da0(longlong param_1,undefined8 *param_2,int param_3,undefined8 *param_4)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  int iStack_b0;
  undefined8 *puStack_a8;
  int iStack_a0;
  undefined8 *puStack_98;
  longlong alStack_88 [3];
  int iStack_70;
  undefined8 auStack_68 [2];
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  alStack_88[1] = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    puVar10 = param_4;
    if (0xf < (ulonglong)param_4[3]) {
      puVar10 = (undefined8 *)*param_4;
    }
    puVar9 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar9 = (undefined8 *)*param_2;
    }
    uVar7 = FUN_18057a310();
    iStack_b0 = *(int *)(param_1 + 0x50);
    uStack_b8 = 0x37f;
    puStack_a8 = puVar9;
    iStack_a0 = param_3;
    puStack_98 = puVar10;
    FUN_18057a4b0(uVar7,2,&UNK_1807e5260,&UNK_1807e5228);
  }
  lVar1 = param_1 + 0x1d8;
  alStack_88[2] = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  alStack_88[0] = 0;
  iVar6 = FUN_180656230(param_1,param_2,alStack_88);
  lVar4 = alStack_88[0];
  if (iVar6 == 0) {
    puVar10 = *(undefined8 **)(alStack_88[0] + 0x30);
    for (puVar9 = (undefined8 *)*puVar10; puVar9 != puVar10; puVar9 = (undefined8 *)*puVar9) {
      if ((*(int *)(puVar9 + 2) == param_3) &&
         (iVar6 = FUN_1805b2b90(puVar9 + 3,param_4), iVar6 == 0)) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          if (0xf < (ulonglong)param_4[3]) {
            param_4 = (undefined8 *)*param_4;
          }
          uVar7 = FUN_18057a310();
          uStack_b8 = 0x38f;
          iStack_b0 = param_3;
          puStack_a8 = param_4;
          FUN_18057a4b0(uVar7,4,&UNK_1807e52d0,&UNK_1807e5228);
        }
        goto code_r0x000180657023;
      }
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    auStack_68[0]._0_1_ = 0;
    iStack_70 = 0xffffffff;
    FUN_180577de0(auStack_68,&UNK_1807c90ad,0);
    iStack_70 = param_3;
    if (auStack_68 != param_4) {
      FUN_180577f30(auStack_68,param_4,0,0xffffffffffffffff);
    }
    lVar2 = *(longlong *)(lVar4 + 0x30);
    lVar8 = FUN_1805a3c60();
    if (*(longlong *)(lVar4 + 0x38) == 0x492492492492491) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
    *(longlong *)(lVar4 + 0x38) = *(longlong *)(lVar4 + 0x38) + 1;
    *(longlong *)(lVar2 + 8) = lVar8;
    **(longlong **)(lVar8 + 8) = lVar8;
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(auStack_68[0]._1_7_,(undefined1)auStack_68[0]));
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    auStack_68[0]._0_1_ = 0;
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar7 = FUN_18057a310();
      iStack_b0 = *(int *)(param_1 + 0x50);
      uStack_b8 = 0x386;
      puStack_a8 = param_2;
      FUN_18057a4b0(uVar7,4,&UNK_1807e52a8,&UNK_1807e5228);
    }
  }
code_r0x000180657023:
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

