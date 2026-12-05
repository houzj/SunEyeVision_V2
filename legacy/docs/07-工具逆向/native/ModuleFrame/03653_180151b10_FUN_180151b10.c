
/* WARNING: Removing unreachable block (ram,0x000180151b8e) */
/* WARNING: Removing unreachable block (ram,0x000180151b99) */
/* WARNING: Removing unreachable block (ram,0x000180151ba6) */
/* WARNING: Removing unreachable block (ram,0x000180151bae) */

undefined4 * FUN_180151b10(undefined4 *param_1)

{
  undefined8 *puVar1;
  undefined8 local_18 [2];
  
  *param_1 = 2;
  param_1[1] = 6;
  *(undefined8 *)(param_1 + 2) = 0;
  *(undefined8 *)(param_1 + 4) = 0;
  *(undefined8 *)(param_1 + 10) = 0;
  *(undefined8 *)(param_1 + 0xc) = 0xb0;
  *(undefined ***)(param_1 + 6) =
       fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  *(undefined4 **)(param_1 + 8) = param_1 + 0xe;
  puVar1 = (undefined8 *)(param_1 + 0x40);
  *(undefined8 *)(param_1 + 0x3a) = 0;
  param_1[0x3c] = 0;
  *(undefined8 *)(param_1 + 0x3e) = 0;
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 0x42) = 0;
  if (puVar1 != local_18) {
    *(undefined8 *)(param_1 + 0x42) = 0;
    *puVar1 = 0;
    return param_1;
  }
  return param_1;
}

