
void FUN_1800a2fb0(longlong param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  uint uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 *_Buf1;
  undefined8 *_Buf2;
  ulonglong _Size;
  longlong local_res18;
  
  puVar1 = *(undefined8 **)(param_1 + 0x180);
  puVar2 = (undefined8 *)*puVar1;
  do {
    if (puVar2 == puVar1) {
      return;
    }
    _Buf1 = puVar2 + 3;
    lVar6 = FUN_1800202d0(param_2,_Buf1);
    if (lVar6 == *param_2) {
LAB_1800a305b:
      lVar7 = FUN_1800a93b0(param_2);
      FUN_180072bb0(param_2,&local_res18,lVar6,lVar7 + 0x20,lVar7);
      lVar6 = local_res18;
    }
    else {
      uVar3 = *(ulonglong *)(lVar6 + 0x30);
      _Buf2 = (undefined8 *)(lVar6 + 0x20);
      if (0xf < *(ulonglong *)(lVar6 + 0x38)) {
        _Buf2 = (undefined8 *)*_Buf2;
      }
      uVar4 = puVar2[5];
      if (0xf < (ulonglong)puVar2[6]) {
        _Buf1 = (undefined8 *)*_Buf1;
      }
      _Size = uVar3;
      if (uVar4 < uVar3) {
        _Size = uVar4;
      }
      if (_Size == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = memcmp(_Buf1,_Buf2,_Size);
      }
      if (uVar5 == 0) {
        if (uVar4 < uVar3) goto LAB_1800a305b;
        uVar5 = (uint)(uVar4 != uVar3);
      }
      if ((int)uVar5 < 0) goto LAB_1800a305b;
    }
    *(undefined4 *)(lVar6 + 0x40) = *(undefined4 *)((longlong)puVar2 + 0x14);
    puVar2 = (undefined8 *)*puVar2;
  } while( true );
}

