
undefined8 * FUN_180187b10(undefined8 *param_1,undefined8 param_2)

{
  undefined8 *_Dst;
  undefined8 uVar1;
  undefined **local_40;
  code *local_38;
  undefined1 local_30;
  undefined **local_28;
  code *local_20;
  undefined1 local_18;
  
  _Dst = (undefined8 *)FUN_180177d50(param_1[1]);
  memset(_Dst,0,0xa8);
  uVar1 = FUN_180177f80(param_1[1],param_2);
  *_Dst = uVar1;
  if (DAT_1802b15f0 != 2) {
    local_40 = google::protobuf::internal::FunctionClosure0::vftable;
    local_38 = FUN_18019ddf0;
    local_30 = 0;
    FUN_18016e380(&DAT_1802b15f0,&local_40);
    FUN_180193c30(&local_40);
  }
  _Dst[1] = DAT_1802b15e8;
  _Dst[2] = *param_1;
  uVar1 = FUN_1801c6f00();
  _Dst[0x12] = uVar1;
  if (DAT_1802b1550 != 2) {
    local_28 = google::protobuf::internal::FunctionClosure0::vftable;
    local_20 = FUN_180185340;
    local_18 = 0;
    FUN_18016e380(&DAT_1802b1550,&local_28);
    FUN_180193c30(&local_28);
  }
  _Dst[0x13] = DAT_1802b1548;
  uVar1 = FUN_1801c6ff0();
  _Dst[0x14] = uVar1;
  *(undefined1 *)(_Dst + 0x10) = 1;
  *(undefined4 *)((longlong)_Dst + 0x7c) = 2;
  return _Dst;
}

