
/* WARNING: Removing unreachable block (ram,0x000180704fe8) */

undefined8 * FUN_180704f90(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  
  puVar9 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar9[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar7 = (undefined8 *)puVar9[1];
    do {
      uVar3 = puVar7[6];
      plVar6 = puVar7 + 4;
      if (0xf < (ulonglong)puVar7[7]) {
        plVar6 = (longlong *)*plVar6;
      }
      puVar5 = param_2;
      if (0xf < uVar2) {
        puVar5 = (undefined8 *)*param_2;
      }
      uVar8 = uVar3;
      if (uVar1 < uVar3) {
        uVar8 = uVar1;
      }
      if (uVar8 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(puVar5,plVar6);
      }
      if (uVar4 == 0) {
        if (uVar3 <= uVar1) {
          uVar4 = (uint)(uVar1 != uVar3);
          goto code_r0x000180705024;
        }
code_r0x00018070502e:
        puVar5 = (undefined8 *)*puVar7;
        puVar9 = puVar7;
      }
      else {
code_r0x000180705024:
        if ((int)uVar4 < 0) goto code_r0x00018070502e;
        puVar5 = (undefined8 *)puVar7[2];
      }
      puVar7 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  return puVar9;
}

