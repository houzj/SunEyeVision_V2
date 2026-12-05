
void FUN_180022410(undefined8 *param_1)

{
  FUN_180022780();
  if ((void *)param_1[0x7a] != (void *)0x0) {
    operator_delete((void *)param_1[0x7a]);
    param_1[0x7a] = 0;
    param_1[0x7b] = 0;
    param_1[0x7c] = 0;
  }
  if ((void *)param_1[0x77] != (void *)0x0) {
    operator_delete((void *)param_1[0x77]);
    param_1[0x77] = 0;
    param_1[0x78] = 0;
    param_1[0x79] = 0;
  }
  if ((void *)param_1[0x72] != (void *)0x0) {
    operator_delete((void *)param_1[0x72]);
    param_1[0x72] = 0;
    param_1[0x73] = 0;
    param_1[0x74] = 0;
  }
  if ((void *)param_1[0x6f] != (void *)0x0) {
    operator_delete((void *)param_1[0x6f]);
    param_1[0x6f] = 0;
    param_1[0x70] = 0;
    param_1[0x71] = 0;
  }
  FUN_180021190(param_1 + 7);
  if ((void *)param_1[3] != (void *)0x0) {
    operator_delete((void *)param_1[3]);
    param_1[3] = 0;
    param_1[4] = 0;
    param_1[5] = 0;
  }
  if ((void *)*param_1 != (void *)0x0) {
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

