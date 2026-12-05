
void * FUN_180155c50(void *param_1,byte param_2)

{
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

