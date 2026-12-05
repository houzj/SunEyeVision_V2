
undefined8 FUN_180745bd8(undefined8 param_1)

{
  undefined8 uVar1;
  longlong lStackX_10;
  undefined8 auStackX_18 [2];
  
  lStackX_10 = DecodePointer(uRam00000001809769a8);
  if (lStackX_10 == -1) {
    uVar1 = _onexit(param_1);
  }
  else {
    func_0x000180746712(8);
    lStackX_10 = DecodePointer(uRam00000001809769a8);
    auStackX_18[0] = DecodePointer(uRam00000001809769a0);
    uVar1 = EncodePointer(param_1);
    uVar1 = func_0x00018074671e(uVar1,&lStackX_10,auStackX_18);
    uRam00000001809769a8 = EncodePointer(lStackX_10);
    uRam00000001809769a0 = EncodePointer(auStackX_18[0]);
    func_0x000180746718(8);
  }
  return uVar1;
}

