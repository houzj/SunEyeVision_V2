
undefined * FUN_18002dfa0(undefined **param_1,char *param_2)

{
  char cVar1;
  char cVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  void *pvVar6;
  char *pcVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong lVar12;
  undefined **local_2a8;
  longlong local_2a0;
  void *local_298;
  void *local_288;
  undefined8 uStack_280;
  undefined8 local_278;
  void *local_270;
  undefined8 uStack_268;
  undefined8 local_260;
  void *local_250;
  void *local_248;
  undefined8 local_238;
  undefined1 local_230 [552];
  
  local_238 = 0xfffffffffffffffe;
  lVar9 = (longlong)param_1[0xd2] - (longlong)param_1[0xd1] >> 0x3f;
  lVar12 = ((longlong)param_1[0xd2] - (longlong)param_1[0xd1]) / 0x38 + lVar9;
  uVar11 = 0;
  if (lVar12 != lVar9) {
    lVar10 = 0;
    do {
      if ((param_1[0x9f][lVar10 + 0x68] & 1) == 0) {
        pcVar7 = param_2;
        do {
          cVar1 = *pcVar7;
          cVar2 = pcVar7[*(longlong *)(param_1[0x9f] + lVar10 + 0x60) - (longlong)param_2];
          if (cVar1 != cVar2) break;
          pcVar7 = pcVar7 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) {
          return (undefined *)0;
        }
      }
      uVar11 = uVar11 + 1;
      lVar10 = lVar10 + 0x70;
    } while (uVar11 < (ulonglong)(lVar12 - lVar9));
  }
  uVar8 = FUN_180028550(&local_2a8);
  FUN_180033a10(param_1 + 0x9f,uVar8);
  if (local_248 != (void *)0x0) {
    operator_delete__(local_248);
    local_248 = (void *)0x0;
  }
  if (local_250 != (void *)0x0) {
    operator_delete__(local_250);
    local_250 = (void *)0x0;
  }
  local_2a8 = YExcel::Record::vftable;
  if (local_270 != (void *)0x0) {
    operator_delete(local_270);
    local_270 = (void *)0x0;
    uStack_268 = 0;
    local_260 = 0;
  }
  if (local_298 != (void *)0x0) {
    operator_delete(local_298);
  }
  uVar8 = FUN_180029680(local_230);
  FUN_180034190(param_1 + 0xce,uVar8);
  FUN_18002e220(local_230);
  local_2a0 = ((longlong)param_1[0xcf] - (longlong)param_1[0xce]) / 0x220 + -1;
  local_288 = (void *)0x0;
  uStack_280 = 0;
  local_278 = 0;
  local_2a8 = param_1;
  FUN_180030500(&local_2a8);
  FUN_180034430(param_1 + 0xd1,&local_2a8);
  pvVar6 = local_288;
  if (local_288 != (void *)0x0) {
    FUN_180038f10(local_288,uStack_280);
    operator_delete(pvVar6);
  }
  puVar3 = param_1[0xa0];
  puVar4 = param_1[0xcf];
  puVar5 = param_1[0xd2];
  puVar3[-8] = 0;
  if (*(void **)(puVar3 + -0x10) != (void *)0x0) {
    operator_delete__(*(void **)(puVar3 + -0x10));
    *(undefined8 *)(puVar3 + -0x10) = 0;
  }
  if (*(void **)(puVar3 + -0x18) != (void *)0x0) {
    operator_delete__(*(void **)(puVar3 + -0x18));
    *(undefined8 *)(puVar3 + -0x18) = 0;
  }
  lVar9 = -1;
  do {
    lVar12 = lVar9;
    lVar9 = lVar12 + 1;
  } while (param_2[lVar9] != '\0');
  pcVar7 = operator_new(lVar12 + 2);
  *(char **)(puVar3 + -0x10) = pcVar7;
  do {
    cVar1 = *param_2;
    *pcVar7 = cVar1;
    param_2 = param_2 + 1;
    pcVar7 = pcVar7 + 1;
  } while (cVar1 != '\0');
  *(ushort *)(puVar4 + -0x68) = *(ushort *)(puVar4 + -0x68) & 0xfdff;
  return puVar5 + -0x38;
}

