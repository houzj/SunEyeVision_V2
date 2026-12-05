
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dd1a0(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  bool bVar3;
  bool bVar4;
  bool bVar5;
  bool bVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  undefined8 uVar10;
  longlong *plVar11;
  ulonglong uVar12;
  undefined1 auStack_c8 [32];
  undefined *puStack_a8;
  undefined4 uStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  bVar6 = false;
  bVar4 = false;
  uStack_98 = 0;
  puVar1 = (undefined8 *)param_2[0xd];
  uVar9 = 0;
  bVar3 = false;
  bVar5 = false;
  if (((((*(int *)(puVar1 + 0xf) == 0) && (bVar3 = bVar4, bVar5 = bVar6, *(int *)(param_2 + 8) == 3)
        ) && (*(int *)(puVar1 + 0xd) == 0)) &&
      ((*(int *)(puVar1 + 9) == 0 && (*(int *)(puVar1 + 0xb) == 0)))) &&
     (*(int *)((longlong)puVar1 + 0x2c) == 2)) {
    uVar10 = FUN_1806dc1f0(auStack_68,*param_2,0);
    uStack_98 = 1;
    uVar10 = FUN_180583260(&uStack_88,uVar10,&UNK_180766d14);
    bVar5 = true;
    bVar3 = true;
    iVar7 = FUN_1805b2b90(*puVar1,uVar10);
    if ((iVar7 != 0) || (param_2[10] != puVar1[3])) goto code_r0x0001806dd25a;
    bVar4 = false;
  }
  else {
code_r0x0001806dd25a:
    bVar4 = true;
  }
  if (bVar3) {
    if (0xf < uStack_70) {
      func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
  }
  if ((bVar5) && (0xf < uStack_50)) {
    func_0x000180745cac(auStack_68[0]);
  }
  if (((bVar4) || (puVar1 = (undefined8 *)puVar1[6], *(int *)(puVar1 + 8) != 1)) ||
     (*(int *)(puVar1 + 7) != 1)) goto code_r0x0001806dd40a;
  plVar11 = (longlong *)*puVar1;
  uVar2 = plVar11[2];
  if (0xf < (ulonglong)plVar11[3]) {
    plVar11 = (longlong *)*plVar11;
  }
  uVar12 = 3;
  if (uVar2 < 3) {
    uVar12 = uVar2;
  }
  uVar8 = uVar9;
  if (uVar12 != 0) {
    uVar8 = func_0x00018074660a(plVar11,&UNK_180762170,uVar12);
  }
  if (uVar8 == 0) {
    if (uVar2 < 3) goto code_r0x0001806dd40a;
    uVar8 = (uint)(uVar2 != 3);
  }
  if (((uVar8 != 0) || (*(int *)(puVar1 + 0x1a) != 1)) || (*(int *)(puVar1 + 0x19) != 2))
  goto code_r0x0001806dd40a;
  plVar11 = (longlong *)puVar1[0x12];
  uVar2 = plVar11[2];
  if (0xf < (ulonglong)plVar11[3]) {
    plVar11 = (longlong *)*plVar11;
  }
  uVar12 = 5;
  if (uVar2 < 5) {
    uVar12 = uVar2;
  }
  if (uVar12 != 0) {
    uVar9 = func_0x00018074660a(plVar11,&UNK_1807e7858);
  }
  if (uVar9 == 0) {
    if (uVar2 < 5) goto code_r0x0001806dd40a;
    uVar9 = (uint)(uVar2 != 5);
  }
  if (uVar9 != 0) goto code_r0x0001806dd40a;
  iVar7 = *(int *)((longlong)puVar1 + 0x3c);
  if (0 < iVar7) {
    if (iVar7 < 3) {
code_r0x0001806dd3a7:
      puStack_a8 = &UNK_180766d50;
    }
    else {
      if (iVar7 < 10) goto code_r0x0001806dd3c8;
      if (iVar7 < 0xd) goto code_r0x0001806dd3a7;
      if (iVar7 != 0xe) goto code_r0x0001806dd3c8;
      puStack_a8 = &UNK_180766d20;
    }
    FUN_1806c8860(param_1,param_2[1],param_3,2);
  }
code_r0x0001806dd3c8:
  if ((*(int *)((longlong)puVar1 + 0xcc) == 0xe) &&
     (*(int *)(*(longlong *)(puVar1[0x20] + 0x30) + 0x10) != 0)) {
    puStack_a8 = &UNK_180766d98;
    FUN_1806c8860(param_1,param_2[1],param_3,2);
  }
code_r0x0001806dd40a:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

