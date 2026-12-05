
undefined8 * FUN_1801b35a0(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong _Size;
  ulonglong uVar8;
  undefined8 *puVar9;
  
  puVar9 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar9[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar7 = (undefined8 *)puVar9[1];
    do {
      puVar6 = param_2;
      if (0xf < uVar2) {
        puVar6 = (undefined8 *)*param_2;
      }
      uVar8 = puVar7[7];
      uVar3 = puVar7[6];
      if (uVar8 < 0x10) {
        puVar5 = puVar7 + 4;
      }
      else {
        puVar5 = (undefined8 *)puVar7[4];
      }
      _Size = uVar1;
      if (uVar3 < uVar1) {
        _Size = uVar3;
      }
      if (_Size == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = memcmp(puVar5,puVar6,_Size);
      }
      if (uVar4 == 0) {
        if (uVar1 <= uVar3) {
          uVar4 = (uint)(uVar3 != uVar1);
          goto LAB_1801b3630;
        }
LAB_1801b3691:
        puVar6 = (undefined8 *)puVar7[2];
      }
      else {
LAB_1801b3630:
        if ((int)uVar4 < 0) goto LAB_1801b3691;
        if (uVar8 < 0x10) {
          puVar6 = puVar7 + 4;
        }
        else {
          puVar6 = (undefined8 *)puVar7[4];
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
          uVar4 = memcmp(puVar5,puVar6,uVar8);
        }
        if (uVar4 == 0) {
          if (uVar3 <= uVar1) {
            uVar4 = (uint)(uVar1 != uVar3);
            goto LAB_1801b367c;
          }
        }
        else {
LAB_1801b367c:
          if ((-1 < (int)uVar4) && (*(int *)(puVar7 + 8) < *(int *)(param_2 + 4)))
          goto LAB_1801b3691;
        }
        puVar6 = (undefined8 *)*puVar7;
        puVar9 = puVar7;
      }
      puVar7 = puVar6;
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  return puVar9;
}

