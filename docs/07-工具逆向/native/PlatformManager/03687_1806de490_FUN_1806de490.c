
ulonglong FUN_1806de490(undefined8 param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  bool bVar3;
  undefined8 *puVar4;
  longlong lVar5;
  uint uVar6;
  int iVar7;
  
  uVar1 = param_2[2];
  bVar3 = false;
  iVar7 = 0;
  uVar6 = 0;
  if (uVar1 != 0) {
    uVar2 = param_2[3];
    lVar5 = 0;
    do {
      puVar4 = param_2;
      if (0xf < uVar2) {
        puVar4 = (undefined8 *)*param_2;
      }
      if (*(char *)((longlong)puVar4 + lVar5) < 'a') {
code_r0x0001806de4d8:
        puVar4 = param_2;
        if (0xf < uVar2) {
          puVar4 = (undefined8 *)*param_2;
        }
        if ('@' < *(char *)((longlong)puVar4 + lVar5)) {
          puVar4 = param_2;
          if (0xf < uVar2) {
            puVar4 = (undefined8 *)*param_2;
          }
          if (*(char *)((longlong)puVar4 + lVar5) < '[') goto code_r0x0001806de53c;
        }
        puVar4 = param_2;
        if (0xf < uVar2) {
          puVar4 = (undefined8 *)*param_2;
        }
        if ('/' < *(char *)((longlong)puVar4 + lVar5)) {
          puVar4 = param_2;
          if (0xf < uVar2) {
            puVar4 = (undefined8 *)*param_2;
          }
          if (*(char *)((longlong)puVar4 + lVar5) < ':') goto code_r0x0001806de53c;
        }
        puVar4 = param_2;
        if (0xf < uVar2) {
          puVar4 = (undefined8 *)*param_2;
        }
        if (*(char *)((longlong)puVar4 + lVar5) == '_') goto code_r0x0001806de53c;
        puVar4 = param_2;
        if (0xf < uVar2) {
          puVar4 = (undefined8 *)*param_2;
        }
        if ((*(char *)((longlong)puVar4 + lVar5) != '.') || (bVar3)) {
          return (ulonglong)puVar4 & 0xffffffffffffff00;
        }
        bVar3 = true;
      }
      else {
        puVar4 = param_2;
        if (0xf < uVar2) {
          puVar4 = (undefined8 *)*param_2;
        }
        if ('z' < *(char *)((longlong)puVar4 + lVar5)) goto code_r0x0001806de4d8;
code_r0x0001806de53c:
        bVar3 = false;
      }
      iVar7 = iVar7 + 1;
      lVar5 = lVar5 + 1;
    } while ((ulonglong)(longlong)iVar7 < uVar1);
    uVar6 = 0;
    if ((uVar1 != 0) && (!bVar3)) {
      uVar6 = 1;
    }
  }
  return (ulonglong)uVar6;
}

