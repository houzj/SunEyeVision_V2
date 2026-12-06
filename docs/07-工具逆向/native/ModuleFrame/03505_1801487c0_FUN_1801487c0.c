
undefined8 * FUN_1801487c0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  puVar3 = operator_new(0xc0);
  if (puVar3 != (undefined8 *)0x0) {
    uVar1 = *param_2;
    uVar2 = param_2[1];
    *param_1 = puVar3;
    puVar3[1] = uVar1;
    puVar3[2] = uVar2;
    *puVar3 = spdlog::details::full_formatter::vftable;
    puVar3[3] = 0;
    puVar3[4] = fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
    puVar3[6] = 0;
    puVar3[5] = puVar3 + 8;
    puVar3[7] = 0x80;
    return param_1;
  }
  *param_1 = 0;
  return param_1;
}

