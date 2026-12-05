
undefined8 * FUN_180704e60(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  
  puVar10 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar10[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar7 = (undefined8 *)puVar10[1];
    do {
      puVar6 = param_2;
      if (0xf < uVar2) {
        puVar6 = (undefined8 *)*param_2;
      }
      uVar9 = puVar7[7];
      uVar3 = puVar7[6];
      if (uVar9 < 0x10) {
        puVar5 = puVar7 + 4;
      }
      else {
        puVar5 = (undefined8 *)puVar7[4];
      }
      uVar8 = uVar1;
      if (uVar3 < uVar1) {
        uVar8 = uVar3;
      }
      if (uVar8 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(puVar5,puVar6);
      }
      if (uVar4 == 0) {
        if (uVar1 <= uVar3) {
          uVar4 = (uint)(uVar3 != uVar1);
          goto code_r0x000180704ef0;
        }
code_r0x000180704f51:
        puVar6 = (undefined8 *)puVar7[2];
      }
      else {
code_r0x000180704ef0:
        if ((int)uVar4 < 0) goto code_r0x000180704f51;
        if (uVar9 < 0x10) {
          puVar6 = puVar7 + 4;
        }
        else {
          puVar6 = (undefined8 *)puVar7[4];
        }
        puVar5 = param_2;
        if (0xf < uVar2) {
          puVar5 = (undefined8 *)*param_2;
        }
        uVar9 = uVar3;
        if (uVar1 < uVar3) {
          uVar9 = uVar1;
        }
        if (uVar9 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(puVar5,puVar6);
        }
        if (uVar4 == 0) {
          if (uVar3 <= uVar1) {
            uVar4 = (uint)(uVar1 != uVar3);
            goto code_r0x000180704f3c;
          }
        }
        else {
code_r0x000180704f3c:
          if ((-1 < (int)uVar4) && (*(int *)(puVar7 + 8) < *(int *)(param_2 + 4)))
          goto code_r0x000180704f51;
        }
        puVar6 = (undefined8 *)*puVar7;
        puVar10 = puVar7;
      }
      puVar7 = puVar6;
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  return puVar10;
}

