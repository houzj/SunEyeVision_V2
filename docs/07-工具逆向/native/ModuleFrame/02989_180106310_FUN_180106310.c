
void * FUN_180106310(void *param_1,uint param_2)

{
  FUN_180106020();
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

