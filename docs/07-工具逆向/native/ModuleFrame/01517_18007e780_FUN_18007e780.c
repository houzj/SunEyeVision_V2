
/* WARNING: Removing unreachable block (ram,0x00018007e837) */
/* WARNING: Removing unreachable block (ram,0x00018007e8d8) */

longlong * FUN_18007e780(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  uint uVar3;
  undefined8 *_Buf1;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  undefined8 *local_res8;
  
  puVar10 = (undefined8 *)*param_1;
  puVar6 = (undefined8 *)puVar10[1];
  local_res8 = puVar10;
  if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
    uVar1 = param_3[2];
    uVar9 = param_3[3];
    puVar7 = puVar6;
    do {
      puVar5 = puVar7 + 4;
      puVar4 = param_3;
      if (0xf < uVar9) {
        puVar4 = (undefined8 *)*param_3;
      }
      uVar2 = puVar7[6];
      _Buf1 = puVar5;
      if (0xf < (ulonglong)puVar7[7]) {
        _Buf1 = (undefined8 *)*puVar5;
      }
      uVar8 = uVar1;
      if (uVar2 < uVar1) {
        uVar8 = uVar2;
      }
      if (uVar8 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = memcmp(_Buf1,puVar4,uVar8);
        uVar9 = param_3[3];
      }
      if (uVar3 == 0) {
        if (uVar1 <= uVar2) {
          uVar3 = (uint)(uVar2 != uVar1);
          goto LAB_18007e819;
        }
LAB_18007e88d:
        puVar5 = (undefined8 *)puVar7[2];
      }
      else {
LAB_18007e819:
        if ((int)uVar3 < 0) goto LAB_18007e88d;
        if (*(char *)((longlong)puVar10 + 0x19) != '\0') {
          if (0xf < (ulonglong)puVar7[7]) {
            puVar5 = (undefined8 *)*puVar5;
          }
          puVar4 = param_3;
          if (0xf < uVar9) {
            puVar4 = (undefined8 *)*param_3;
          }
          uVar8 = uVar2;
          if (uVar1 < uVar2) {
            uVar8 = uVar1;
          }
          if (uVar8 == 0) {
            uVar3 = 0;
          }
          else {
            uVar3 = memcmp(puVar4,puVar5,uVar8);
            uVar9 = param_3[3];
          }
          if (uVar3 == 0) {
            if (uVar2 <= uVar1) {
              uVar3 = (uint)(uVar1 != uVar2);
              goto LAB_18007e87c;
            }
          }
          else {
LAB_18007e87c:
            if (-1 < (int)uVar3) goto LAB_18007e883;
          }
          puVar10 = puVar7;
        }
LAB_18007e883:
        puVar5 = (undefined8 *)*puVar7;
        local_res8 = puVar7;
      }
      puVar7 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
    puVar6 = (undefined8 *)*puVar10;
  }
  if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
    uVar1 = param_3[2];
    uVar9 = param_3[3];
    puVar7 = puVar10;
    do {
      puVar10 = puVar6;
      uVar2 = puVar10[6];
      puVar6 = puVar10 + 4;
      if (0xf < (ulonglong)puVar10[7]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      puVar5 = param_3;
      if (0xf < uVar9) {
        puVar5 = (undefined8 *)*param_3;
      }
      uVar8 = uVar2;
      if (uVar1 < uVar2) {
        uVar8 = uVar1;
      }
      if (uVar8 == 0) {
        uVar3 = 0;
      }
      else {
        uVar3 = memcmp(puVar5,puVar6,uVar8);
      }
      if (uVar3 == 0) {
        if (uVar2 <= uVar1) {
          uVar3 = (uint)(uVar1 != uVar2);
          goto LAB_18007e915;
        }
LAB_18007e91f:
        puVar6 = (undefined8 *)*puVar10;
      }
      else {
LAB_18007e915:
        if ((int)uVar3 < 0) goto LAB_18007e91f;
        puVar6 = (undefined8 *)puVar10[2];
        puVar10 = puVar7;
      }
      puVar7 = puVar10;
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  param_2[1] = (longlong)puVar10;
  *param_2 = (longlong)local_res8;
  return param_2;
}

