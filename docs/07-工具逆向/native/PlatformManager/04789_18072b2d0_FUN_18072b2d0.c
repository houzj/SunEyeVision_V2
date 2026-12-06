
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072b2d0(longlong param_1,longlong *param_2,int *param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  int *piVar4;
  ulonglong uVar5;
  int iVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  int iStack_84;
  int aiStack_80 [2];
  undefined8 uStack_78;
  undefined1 auStack_70 [56];
  ulonglong uStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  iStack_84 = 0;
  if (*(longlong *)(param_1 + 8) == 0) {
    auStack_88[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_70,3,&UNK_180771270,0xa0);
    iStack_84 = 1;
    uVar3 = FUN_1806e5700(uVar3,&UNK_180771388);
    func_0x0001806e5630(auStack_88,uVar3);
    FUN_1806e55d0(auStack_70);
  }
  puVar8 = *(undefined8 **)(param_1 + 8);
  uVar1 = puVar8[2];
  uVar5 = puVar8[3];
  iVar6 = (int)uVar1;
  if ((ulonglong)(longlong)iVar6 < uVar5) {
    uVar2 = uVar5;
    if (uVar5 <= uVar1) goto code_r0x00018072b422;
code_r0x00018072b432:
    FUN_180581f70(puVar8,uVar5 - uVar1,0);
  }
  else {
    if (0x3fffffff < iVar6) {
      auStack_88[0] = 0;
      uVar3 = func_0x0001806e5510(auStack_70,2,&UNK_180771270,0xad);
      uVar3 = FUN_1806e5700(uVar3,&UNK_1807713a8);
      uVar3 = FUN_1806e5700(uVar3,&UNK_1807713e0);
      func_0x0001806e5630(auStack_88,uVar3);
      FUN_1806e55d0(auStack_70);
      goto code_r0x00018072b46f;
    }
    iStack_84 = 0x10;
    aiStack_80[0] = iVar6 * 2;
    piVar4 = &iStack_84;
    if (0xf < iVar6 * 2) {
      piVar4 = aiStack_80;
    }
    uVar5 = (ulonglong)*piVar4;
    if (uVar1 < uVar5) goto code_r0x00018072b432;
    uVar2 = puVar8[3];
code_r0x00018072b422:
    puVar8[2] = uVar5;
    if (0xf < uVar2) {
      puVar8 = (undefined8 *)*puVar8;
    }
    *(undefined1 *)((longlong)puVar8 + uVar5) = 0;
  }
  puVar8 = *(undefined8 **)(param_1 + 8);
  puVar7 = (undefined8 *)0x0;
  if ((puVar8[2] != 0) && (puVar7 = puVar8, 0xf < (ulonglong)puVar8[3])) {
    puVar7 = (undefined8 *)*puVar8;
  }
  *param_2 = (longlong)iVar6 + (longlong)puVar7;
  *param_3 = *(int *)(*(longlong *)(param_1 + 8) + 0x10) - iVar6;
code_r0x00018072b46f:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

