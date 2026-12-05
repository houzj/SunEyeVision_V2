
char * FUN_1806dc1f0(char *param_1,undefined8 *param_2,char param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  char cVar3;
  undefined8 *puVar4;
  char *pcVar5;
  char *pcVar6;
  longlong lVar7;
  int iVar8;
  bool bVar9;
  
  bVar9 = param_3 == '\0';
  param_1[0x18] = '\x0f';
  param_1[0x19] = '\0';
  param_1[0x1a] = '\0';
  param_1[0x1b] = '\0';
  param_1[0x1c] = '\0';
  param_1[0x1d] = '\0';
  param_1[0x1e] = '\0';
  param_1[0x1f] = '\0';
  param_1[0x10] = '\0';
  param_1[0x11] = '\0';
  param_1[0x12] = '\0';
  param_1[0x13] = '\0';
  param_1[0x14] = '\0';
  param_1[0x15] = '\0';
  param_1[0x16] = '\0';
  param_1[0x17] = '\0';
  *param_1 = '\0';
  uVar1 = param_2[2];
  uVar2 = *(ulonglong *)(param_1 + 0x10);
  if (((uVar2 <= uVar1) && (*(ulonglong *)(param_1 + 0x18) != uVar1)) &&
     (cVar3 = FUN_180578080(param_1,uVar1,1,param_4,1,0xfffffffffffffffe), cVar3 != '\0')) {
    *(ulonglong *)(param_1 + 0x10) = uVar2;
    pcVar6 = param_1;
    if (0xf < *(ulonglong *)(param_1 + 0x18)) {
      pcVar6 = *(char **)param_1;
    }
    pcVar6[uVar2] = '\0';
  }
  iVar8 = 0;
  if (param_2[2] != 0) {
    lVar7 = 0;
    do {
      uVar1 = param_2[3];
      puVar4 = param_2;
      if (0xf < uVar1) {
        puVar4 = (undefined8 *)*param_2;
      }
      if (*(char *)(lVar7 + (longlong)puVar4) == '_') {
        bVar9 = true;
      }
      else if (bVar9) {
        puVar4 = param_2;
        if (0xf < uVar1) {
          puVar4 = (undefined8 *)*param_2;
        }
        if (*(char *)(lVar7 + (longlong)puVar4) < 'a') {
code_r0x0001806dc2fa:
          puVar4 = param_2;
          if (0xf < uVar1) {
            puVar4 = (undefined8 *)*param_2;
          }
          cVar3 = *(char *)((longlong)puVar4 + lVar7);
        }
        else {
          puVar4 = param_2;
          if (0xf < uVar1) {
            puVar4 = (undefined8 *)*param_2;
          }
          if ('z' < *(char *)((longlong)puVar4 + lVar7)) goto code_r0x0001806dc2fa;
          puVar4 = param_2;
          if (0xf < uVar1) {
            puVar4 = (undefined8 *)*param_2;
          }
          cVar3 = *(char *)((longlong)puVar4 + lVar7) + -0x20;
        }
        pcVar6 = param_1;
        if (0xf < *(ulonglong *)(param_1 + 0x18)) {
          pcVar6 = *(char **)param_1;
        }
        pcVar6 = pcVar6 + *(longlong *)(param_1 + 0x10);
        pcVar5 = param_1;
        if (0xf < *(ulonglong *)(param_1 + 0x18)) {
          pcVar5 = *(char **)param_1;
        }
        if (pcVar6 != (char *)0x0) {
          pcVar6 = pcVar6 + -(longlong)pcVar5;
        }
        FUN_1806526f0(param_1,pcVar6,1,cVar3);
        bVar9 = false;
      }
      else {
        puVar4 = param_2;
        if (0xf < uVar1) {
          puVar4 = (undefined8 *)*param_2;
        }
        pcVar6 = param_1;
        if (0xf < *(ulonglong *)(param_1 + 0x18)) {
          pcVar6 = *(char **)param_1;
        }
        pcVar6 = pcVar6 + *(longlong *)(param_1 + 0x10);
        pcVar5 = param_1;
        if (0xf < *(ulonglong *)(param_1 + 0x18)) {
          pcVar5 = *(char **)param_1;
        }
        if (pcVar6 != (char *)0x0) {
          pcVar6 = pcVar6 + -(longlong)pcVar5;
        }
        FUN_1806526f0(param_1,pcVar6,1,*(undefined1 *)((longlong)puVar4 + lVar7));
      }
      iVar8 = iVar8 + 1;
      lVar7 = lVar7 + 1;
    } while ((ulonglong)(longlong)iVar8 < (ulonglong)param_2[2]);
  }
  if ((param_3 != '\0') && (*(longlong *)(param_1 + 0x10) != 0)) {
    uVar1 = *(ulonglong *)(param_1 + 0x18);
    pcVar6 = param_1;
    if (0xf < uVar1) {
      pcVar6 = *(char **)param_1;
    }
    if ('@' < *pcVar6) {
      pcVar6 = param_1;
      if (0xf < uVar1) {
        pcVar6 = *(char **)param_1;
      }
      if (*pcVar6 < '[') {
        pcVar5 = param_1;
        pcVar6 = param_1;
        if (0xf < uVar1) {
          pcVar5 = *(char **)param_1;
          pcVar6 = *(char **)param_1;
        }
        *pcVar5 = *pcVar6 + ' ';
      }
    }
  }
  return param_1;
}

