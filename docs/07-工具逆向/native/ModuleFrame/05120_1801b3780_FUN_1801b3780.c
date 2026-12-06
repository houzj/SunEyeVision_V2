
/* WARNING: Removing unreachable block (ram,0x0001801b37d8) */

undefined8 * FUN_1801b3780(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 *_Buf1;
  undefined8 *puVar5;
  undefined8 *puVar6;
  ulonglong _Size;
  undefined8 *puVar7;
  
  puVar7 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar7[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar6 = (undefined8 *)puVar7[1];
    do {
      uVar3 = puVar6[6];
      puVar5 = puVar6 + 4;
      if (0xf < (ulonglong)puVar6[7]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      _Buf1 = param_2;
      if (0xf < uVar2) {
        _Buf1 = (undefined8 *)*param_2;
      }
      _Size = uVar3;
      if (uVar1 < uVar3) {
        _Size = uVar1;
      }
      if (_Size == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = memcmp(_Buf1,puVar5,_Size);
      }
      if (uVar4 == 0) {
        if (uVar3 <= uVar1) {
          uVar4 = (uint)(uVar1 != uVar3);
          goto LAB_1801b3814;
        }
LAB_1801b381e:
        puVar5 = (undefined8 *)*puVar6;
        puVar7 = puVar6;
      }
      else {
LAB_1801b3814:
        if ((int)uVar4 < 0) goto LAB_1801b381e;
        puVar5 = (undefined8 *)puVar6[2];
      }
      puVar6 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  return puVar7;
}

