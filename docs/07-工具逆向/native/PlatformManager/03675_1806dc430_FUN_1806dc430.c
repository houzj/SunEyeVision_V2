
undefined8 * FUN_1806dc430(undefined8 *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  undefined1 *puVar3;
  int iVar4;
  longlong lVar5;
  char cVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  uVar7 = 1;
  iVar4 = 0;
  if (param_2[2] != 0) {
    lVar5 = 0;
    do {
      uVar1 = param_2[3];
      puVar2 = param_2;
      if (0xf < uVar1) {
        puVar2 = (undefined8 *)*param_2;
      }
      if (*(char *)((longlong)puVar2 + lVar5) != '_') {
        puVar2 = param_2;
        if (0xf < uVar1) {
          puVar2 = (undefined8 *)*param_2;
        }
        if (*(char *)((longlong)puVar2 + lVar5) < 'A') {
code_r0x0001806dc4e2:
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          cVar6 = *(char *)((longlong)puVar2 + lVar5);
        }
        else {
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('Z' < *(char *)((longlong)puVar2 + lVar5)) goto code_r0x0001806dc4e2;
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          cVar6 = *(char *)((longlong)puVar2 + lVar5) + ' ';
        }
        puVar2 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar2 = (undefined8 *)*param_1;
        }
        puVar3 = (undefined1 *)(param_1[2] + (longlong)puVar2);
        puVar2 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar2 = (undefined8 *)*param_1;
        }
        if (puVar3 != (undefined1 *)0x0) {
          puVar3 = puVar3 + -(longlong)puVar2;
        }
        FUN_1806526f0(param_1,puVar3,1,cVar6,uVar7,uVar8);
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 1;
    } while ((ulonglong)(longlong)iVar4 < (ulonglong)param_2[2]);
  }
  return param_1;
}

