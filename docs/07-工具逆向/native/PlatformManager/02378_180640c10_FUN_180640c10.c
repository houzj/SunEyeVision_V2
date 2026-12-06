
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180640c10(int *param_1,int *param_2,char param_3)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined4 *puVar4;
  int *piVar5;
  undefined2 *puVar6;
  short *psVar7;
  uint uVar8;
  ulonglong uVar10;
  undefined1 auStack_108 [32];
  undefined8 uStack_e8;
  undefined2 uStack_e0;
  undefined6 uStack_de;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 auStack_c0 [56];
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [32];
  ulonglong uStack_48;
  ulonglong uVar9;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  if (*(longlong *)(param_1 + 2) != 0) {
    fclose();
    param_1[2] = 0;
    param_1[3] = 0;
  }
  psVar7 = (short *)&UNK_1807e3e4c;
  if (param_3 != '\0') {
    psVar7 = (short *)&UNK_1807c9254;
  }
  piVar1 = param_1 + 4;
  if (piVar1 != param_2) {
    FUN_180582500(piVar1,param_2,0,0xffffffffffffffff);
  }
  uVar9 = 0;
  if (0 < *param_1) {
    do {
      uStack_c8 = 7;
      uStack_d0 = 0;
      uStack_e0 = 0;
      uVar10 = 0;
      if (*psVar7 != 0) {
        uVar10 = 0xffffffffffffffff;
        do {
          uVar10 = uVar10 + 1;
        } while (psVar7[uVar10] != 0);
      }
      FUN_180582c10(&uStack_e0,psVar7,uVar10);
      puVar6 = &uStack_e0;
      if (7 < uStack_c8) {
        puVar6 = (undefined2 *)CONCAT62(uStack_de,uStack_e0);
      }
      piVar5 = param_2;
      if (7 < *(ulonglong *)(param_2 + 6)) {
        piVar5 = *(int **)param_2;
      }
      lVar2 = _wfsopen(piVar5,puVar6);
      *(longlong *)(param_1 + 2) = lVar2;
      if (7 < uStack_c8) {
        __3_YAXPEAX_Z(CONCAT62(uStack_de,uStack_e0));
      }
      if (lVar2 != 0) goto code_r0x000180640da4;
      Sleep(param_1[1]);
      uVar8 = (int)uVar9 + 1;
      uVar9 = (ulonglong)uVar8;
    } while ((int)uVar8 < *param_1);
  }
  uVar3 = FUN_18063cf50(&uStack_e0,piVar1);
  uVar3 = FUN_180596dd0(auStack_88,&UNK_1807e3e68,uVar3);
  uVar3 = FUN_180583260(auStack_68,uVar3,&UNK_1807e3e58);
  puVar4 = (undefined4 *)_errno();
  FUN_18063ca70(auStack_c0,uVar3,*puVar4);
  func_0x0001807464e2(auStack_c0,&UNK_18084e428);
code_r0x000180640da4:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_108);
  return;
}

