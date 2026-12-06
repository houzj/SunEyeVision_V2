
ulonglong FUN_1801e3660(longlong *param_1,longlong *param_2,longlong *param_3)

{
  ulonglong uVar1;
  int iVar2;
  longlong *plVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 *_Buf1;
  uint uVar7;
  size_t _Size;
  undefined1 local_18 [16];
  
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,local_18);
  lVar6 = *plVar3;
  _Buf1 = *(undefined8 **)(lVar6 + 8);
  uVar1 = _Buf1[2];
  if (0xf < (ulonglong)_Buf1[3]) {
    _Buf1 = (undefined8 *)*_Buf1;
  }
  _Size = 0x13;
  if (uVar1 < 0x13) {
    _Size = uVar1;
  }
  if (_Size == 0) {
    iVar2 = 0;
  }
  else {
    iVar2 = memcmp(_Buf1,"google.protobuf.Any",_Size);
  }
  uVar4 = (ulonglong)iVar2;
  if (uVar4 == 0) {
    if (uVar1 < 0x13) goto LAB_1801e3718;
    uVar4 = CONCAT71((int7)(int3)((uint)iVar2 >> 8),uVar1 != 0x13);
  }
  if ((int)uVar4 == 0) {
    uVar7 = 1;
    lVar5 = FUN_180183840(lVar6,1);
    *param_2 = lVar5;
    lVar6 = FUN_180183840(lVar6,2);
    *param_3 = lVar6;
    if ((((*param_2 == 0) || (*(int *)(*param_2 + 0x3c) != 9)) || (lVar6 == 0)) ||
       (*(int *)(lVar6 + 0x3c) != 0xc)) {
      uVar7 = 0;
    }
    return (ulonglong)uVar7;
  }
LAB_1801e3718:
  return uVar4 & 0xffffffffffffff00;
}

