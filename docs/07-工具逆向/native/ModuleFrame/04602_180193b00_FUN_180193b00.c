
exception * FUN_180193b00(exception *param_1,exception *param_2)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  std::exception::exception(param_1,param_2);
  *(undefined ***)param_1 = google::protobuf::FatalException::vftable;
  *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_2 + 0x18);
  *(undefined4 *)(param_1 + 0x20) = *(undefined4 *)(param_2 + 0x20);
  *(undefined8 *)(param_1 + 0x40) = 0xf;
  *(undefined8 *)(param_1 + 0x38) = 0;
  param_1[0x28] = (exception)0x0;
  FUN_180006470(param_1 + 0x28,param_2 + 0x28,0,0xffffffffffffffff,uVar1);
  return param_1;
}

