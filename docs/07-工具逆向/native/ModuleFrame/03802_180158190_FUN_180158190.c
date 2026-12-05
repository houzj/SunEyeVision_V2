
exception * FUN_180158190(exception *param_1,exception *param_2)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  std::exception::exception(param_1,param_2);
  *(undefined ***)param_1 = spdlog::spdlog_ex::vftable;
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  param_1[0x18] = (exception)0x0;
  FUN_180006470(param_1 + 0x18,param_2 + 0x18,0,0xffffffffffffffff,uVar1);
  return param_1;
}

