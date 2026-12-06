
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18018aee0(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  longlong *plVar1;
  ulonglong uVar2;
  bool bVar3;
  bool bVar4;
  bool bVar5;
  bool bVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  size_t sVar12;
  undefined1 auStack_c8 [32];
  char *local_a8;
  undefined4 local_98;
  undefined8 local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_90 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  bVar6 = false;
  bVar4 = false;
  local_98 = 0;
  puVar11 = (undefined8 *)param_2[0xd];
  uVar9 = 0;
  bVar3 = false;
  bVar5 = false;
  if ((((*(int *)(puVar11 + 0xf) == 0) && (bVar3 = bVar4, bVar5 = bVar6, *(int *)(param_2 + 8) == 3)
       ) && (*(int *)(puVar11 + 0xd) == 0)) &&
     (((*(int *)(puVar11 + 9) == 0 && (*(int *)(puVar11 + 0xb) == 0)) &&
      (*(int *)((longlong)puVar11 + 0x2c) == 2)))) {
    uVar10 = FUN_180189f30(local_68,*param_2,0);
    local_98 = 1;
    uVar10 = FUN_18001f730(&local_88,uVar10,"Entry");
    bVar5 = true;
    bVar3 = true;
    iVar7 = FUN_180020a60(*puVar11,uVar10);
    if ((iVar7 != 0) || (param_2[10] != puVar11[3])) goto LAB_18018af9a;
    bVar4 = false;
  }
  else {
LAB_18018af9a:
    bVar4 = true;
  }
  if (bVar3) {
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
  }
  if ((bVar5) && (0xf < local_50)) {
    operator_delete(local_68[0]);
  }
  if (((bVar4) || (plVar1 = (longlong *)puVar11[6], (int)plVar1[8] != 1)) || ((int)plVar1[7] != 1))
  {
    return 0;
  }
  puVar11 = (undefined8 *)*plVar1;
  uVar2 = puVar11[2];
  if (0xf < (ulonglong)puVar11[3]) {
    puVar11 = (undefined8 *)*puVar11;
  }
  sVar12 = 3;
  if (uVar2 < 3) {
    sVar12 = uVar2;
  }
  uVar8 = uVar9;
  if (sVar12 != 0) {
    uVar8 = memcmp(puVar11,&DAT_1802094e8,sVar12);
  }
  if (uVar8 == 0) {
    if (uVar2 < 3) {
      return 0;
    }
    uVar8 = (uint)(uVar2 != 3);
  }
  if (uVar8 != 0) {
    return 0;
  }
  if ((int)plVar1[0x1a] != 1) {
    return 0;
  }
  if ((int)plVar1[0x19] != 2) {
    return 0;
  }
  puVar11 = (undefined8 *)plVar1[0x12];
  uVar2 = puVar11[2];
  if (0xf < (ulonglong)puVar11[3]) {
    puVar11 = (undefined8 *)*puVar11;
  }
  sVar12 = 5;
  if (uVar2 < 5) {
    sVar12 = uVar2;
  }
  if (sVar12 != 0) {
    uVar9 = memcmp(puVar11,"value",sVar12);
  }
  if (uVar9 == 0) {
    if (uVar2 < 5) {
      return 0;
    }
    uVar9 = (uint)(uVar2 != 5);
  }
  if (uVar9 != 0) {
    return 0;
  }
  iVar7 = *(int *)((longlong)plVar1 + 0x3c);
  if (iVar7 < 1) goto LAB_18018b108;
  if (iVar7 < 3) {
LAB_18018b0e7:
    local_a8 = "Key in map fields cannot be float/double, bytes or message types.";
  }
  else {
    if (iVar7 < 10) goto LAB_18018b108;
    if (iVar7 < 0xd) goto LAB_18018b0e7;
    if (iVar7 != 0xe) goto LAB_18018b108;
    local_a8 = "Key in map fields cannot be enum types.";
  }
  FUN_1801765a0(param_1,param_2[1],param_3,2);
LAB_18018b108:
  if ((*(int *)((longlong)plVar1 + 0xcc) == 0xe) &&
     (*(int *)(*(longlong *)(plVar1[0x20] + 0x30) + 0x10) != 0)) {
    local_a8 = "Enum value in map must define 0 as the first value.";
    FUN_1801765a0(param_1,param_2[1],param_3,2);
  }
  return 1;
}

