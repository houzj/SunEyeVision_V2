
void FUN_180105c30(undefined8 *param_1)

{
  int iVar1;
  
  iVar1 = *(int *)((longlong)param_1 + 100);
  *param_1 = tinyxml2::MemPoolT<120>::vftable;
  while (iVar1 != 0) {
    *(int *)((longlong)param_1 + 100) = *(int *)((longlong)param_1 + 100) + -1;
    operator_delete(*(void **)(param_1[1] + (longlong)*(int *)((longlong)param_1 + 100) * 8));
    iVar1 = *(int *)((longlong)param_1 + 100);
  }
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  if ((undefined8 *)param_1[1] != param_1 + 2) {
    operator_delete__((undefined8 *)param_1[1]);
  }
  *param_1 = tinyxml2::MemPool::vftable;
  return;
}

