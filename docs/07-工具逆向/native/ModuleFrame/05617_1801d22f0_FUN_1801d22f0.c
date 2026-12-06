
void FUN_1801d22f0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined8 *_Buf1;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  uint uVar8;
  ulonglong _Size;
  undefined1 local_40 [16];
  void *local_30;
  longlong lStack_28;
  undefined8 local_20;
  
  plVar3 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_40);
  lVar1 = *plVar3;
  plVar3 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  _Buf1 = *(undefined8 **)(lVar1 + 8);
  uVar7 = 0;
  uVar8 = 0;
  uVar6 = uVar7;
  if (s_google_protobuf_Any_180219f50[0] != '\0') {
    uVar5 = 0xffffffffffffffff;
    do {
      lVar1 = uVar5 + 1;
      uVar6 = uVar5 + 1;
      uVar5 = uVar5 + 1;
    } while ("google.protobuf.Any"[lVar1] != '\0');
  }
  uVar5 = _Buf1[2];
  if (0xf < (ulonglong)_Buf1[3]) {
    _Buf1 = (undefined8 *)*_Buf1;
  }
  _Size = uVar6;
  if (uVar5 < uVar6) {
    _Size = uVar5;
  }
  if (_Size != 0) {
    uVar8 = memcmp(_Buf1,"google.protobuf.Any",_Size);
  }
  if (uVar8 == 0) {
    if (uVar5 < uVar6) {
      uVar8 = 0xffffffff;
    }
    else {
      uVar8 = (uint)(uVar5 != uVar6);
    }
  }
  if (((uVar8 != 0) || (*(char *)(param_1 + 9) == '\0')) ||
     (cVar2 = FUN_1801d25f0(param_1,param_2,param_3), cVar2 == '\0')) {
    local_30 = (void *)0x0;
    lStack_28 = 0;
    local_20 = 0;
    (**(code **)(*plVar3 + 0x78))(plVar3,param_2,&local_30);
    if (*(char *)(param_1 + 8) != '\0') {
      FUN_1801cd070(local_30,lStack_28,lStack_28 - (longlong)local_30 >> 3,0);
    }
    uVar6 = uVar7;
    if (lStack_28 - (longlong)local_30 >> 3 != 0) {
      do {
        FUN_1801d2b20(param_1,param_2,plVar3,*(undefined8 *)(uVar7 + (longlong)local_30),param_3);
        uVar8 = (int)uVar6 + 1;
        uVar7 = uVar7 + 8;
        uVar6 = (ulonglong)uVar8;
      } while ((ulonglong)(longlong)(int)uVar8 < (ulonglong)(lStack_28 - (longlong)local_30 >> 3));
    }
    if (*(char *)(param_1 + 7) == '\0') {
      uVar4 = (**(code **)(*plVar3 + 8))(plVar3,param_2);
      FUN_1801d4080(param_1,uVar4,param_3);
    }
    if (local_30 != (void *)0x0) {
      operator_delete(local_30);
    }
  }
  return;
}

