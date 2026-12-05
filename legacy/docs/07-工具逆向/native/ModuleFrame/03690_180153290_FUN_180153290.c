
undefined8 *
FUN_180153290(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 *param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 local_48 [16];
  undefined8 local_38;
  undefined8 local_30;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  puVar1 = operator_new(0x78);
  puVar2 = (undefined8 *)0x0;
  if (puVar1 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar1 + 1) = 1;
    *(undefined4 *)((longlong)puVar1 + 0xc) = 1;
    *puVar1 = std::_Ref_count_obj<spdlog::logger>::vftable;
    puVar2 = puVar1;
    if (puVar1 + 2 != (undefined8 *)0x0) {
      local_30 = 0xf;
      local_38 = 0;
      local_48[0] = 0;
      FUN_18001f540(local_48,param_2);
      FUN_180153560(puVar1 + 2,local_48,*param_3,*param_4,uVar3,uVar4);
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar2 + 2,puVar2);
  return param_1;
}

