
undefined8 *
FUN_180151a00(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  short *psVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined2 local_48 [8];
  undefined8 local_38;
  undefined8 local_30;
  
  puVar4 = (undefined8 *)0x0;
  puVar2 = operator_new(0x98);
  puVar3 = puVar4;
  if (puVar2 != (undefined8 *)0x0) {
    *(undefined4 *)(puVar2 + 1) = 1;
    *(undefined4 *)((longlong)puVar2 + 0xc) = 1;
    *puVar2 = std::_Ref_count_obj<spdlog::sinks::rotating_file_sink<std::mutex>_>::vftable;
    puVar3 = puVar2;
    if (puVar2 + 2 != (undefined8 *)0x0) {
      psVar1 = (short *)*param_2;
      local_30 = 7;
      local_38 = 0;
      local_48[0] = 0;
      if (*psVar1 != 0) {
        puVar4 = (undefined8 *)0xffffffffffffffff;
        do {
          puVar4 = (undefined8 *)((longlong)puVar4 + 1);
        } while (psVar1[(longlong)puVar4] != 0);
      }
      FUN_18003f2e0(local_48,psVar1,puVar4);
      FUN_1801518b0(puVar2 + 2,local_48,*param_3,*param_4);
    }
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180015c40(param_1,puVar3 + 2,puVar3);
  return param_1;
}

