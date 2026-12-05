
undefined8 * FUN_1805b2d70(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  ulonglong uVar9;
  
  puVar8 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar7 = (undefined8 *)puVar8[1];
    do {
      plVar5 = puVar7 + 4;
      puVar6 = param_2;
      if (0xf < uVar2) {
        puVar6 = (undefined8 *)*param_2;
      }
      uVar3 = puVar7[6];
      if (0xf < (ulonglong)puVar7[7]) {
        plVar5 = (longlong *)*plVar5;
      }
      uVar9 = uVar1;
      if (uVar3 < uVar1) {
        uVar9 = uVar3;
      }
      if (uVar9 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(plVar5,puVar6);
      }
      if (uVar4 == 0) {
        if (uVar1 <= uVar3) {
          uVar4 = (uint)(uVar3 != uVar1);
          goto code_r0x0001805b2dee;
        }
code_r0x0001805b2dfa:
        puVar6 = (undefined8 *)puVar7[2];
      }
      else {
code_r0x0001805b2dee:
        if ((int)uVar4 < 0) goto code_r0x0001805b2dfa;
        puVar6 = (undefined8 *)*puVar7;
        puVar8 = puVar7;
      }
      puVar7 = puVar6;
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  return puVar8;
}

