
undefined8 * FUN_1801b36d0(longlong *param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 *puVar5;
  undefined8 *_Buf2;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong _Size;
  
  puVar7 = (undefined8 *)*param_1;
  if (*(char *)((longlong)puVar7[1] + 0x19) == '\0') {
    uVar1 = param_2[2];
    uVar2 = param_2[3];
    puVar6 = (undefined8 *)puVar7[1];
    do {
      puVar5 = puVar6 + 4;
      _Buf2 = param_2;
      if (0xf < uVar2) {
        _Buf2 = (undefined8 *)*param_2;
      }
      uVar3 = puVar6[6];
      if (0xf < (ulonglong)puVar6[7]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      _Size = uVar1;
      if (uVar3 < uVar1) {
        _Size = uVar3;
      }
      if (_Size == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = memcmp(puVar5,_Buf2,_Size);
      }
      if (uVar4 == 0) {
        if (uVar1 <= uVar3) {
          uVar4 = (uint)(uVar3 != uVar1);
          goto LAB_1801b374e;
        }
LAB_1801b375a:
        puVar5 = (undefined8 *)puVar6[2];
      }
      else {
LAB_1801b374e:
        if ((int)uVar4 < 0) goto LAB_1801b375a;
        puVar5 = (undefined8 *)*puVar6;
        puVar7 = puVar6;
      }
      puVar6 = puVar5;
    } while (*(char *)((longlong)puVar5 + 0x19) == '\0');
  }
  return puVar7;
}

