
void FUN_18011d540(longlong param_1)

{
  undefined1 local_70 [16];
  undefined8 local_60;
  undefined8 local_58;
  undefined1 local_50 [16];
  undefined8 local_40;
  undefined8 local_38;
  undefined1 local_30 [16];
  undefined8 local_20;
  undefined8 local_18;
  
  local_58 = 0xf;
  local_60 = 0;
  local_70[0] = 0;
  FUN_180006470(local_70,param_1 + 8,0,0xffffffffffffffff);
  local_38 = 0xf;
  local_40 = 0;
  local_50[0] = 0;
  FUN_180006470(local_50,param_1 + 0x28,0,0xffffffffffffffff);
  local_18 = 0xf;
  local_20 = 0;
  local_30[0] = 0;
  FUN_180006470(local_30,param_1 + 0x48,0,0xffffffffffffffff);
  FUN_18011d640(param_1,*(undefined8 *)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x70),
                *(undefined4 *)(param_1 + 0x68),local_30,local_50,local_70);
  return;
}

