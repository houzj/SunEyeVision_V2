
void FUN_180010e6c(uint *param_1,uint param_2)

{
  func_0x000180012004();
  **(uint **)(param_1 + 4) = param_2 & 0xfffffff;
  *param_1 = (uint)(**(int **)(param_1 + 4) != 0);
  return;
}

