
void FUN_1800f2a50(longlong param_1,longlong *param_2)

{
  *(longlong *)param_2[1] = *param_2;
  *(longlong *)(*param_2 + 8) = param_2[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  FUN_18001ee90(param_2 + 3);
  operator_delete((void *)param_2[3]);
  operator_delete(param_2);
  return;
}

