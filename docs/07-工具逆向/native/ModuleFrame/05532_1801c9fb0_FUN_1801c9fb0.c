
undefined8 * FUN_1801c9fb0(longlong param_1)

{
  undefined8 uVar1;
  undefined8 *_Dst;
  
  _Dst = operator_new((longlong)**(int **)(param_1 + 8));
  memset(_Dst,0,(longlong)**(int **)(param_1 + 8));
  if (_Dst == (undefined8 *)0x0) {
    _Dst = (undefined8 *)0x0;
  }
  else {
    uVar1 = *(undefined8 *)(param_1 + 8);
    *_Dst = google::protobuf::DynamicMessage::vftable;
    _Dst[1] = uVar1;
    *(undefined4 *)(_Dst + 2) = 0;
    FUN_1801ca120(_Dst);
  }
  return _Dst;
}

