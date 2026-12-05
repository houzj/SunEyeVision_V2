
void FUN_1801580e0(exception *param_1)

{
  if (0xf < *(ulonglong *)(param_1 + 0x30)) {
    operator_delete(*(void **)(param_1 + 0x18));
  }
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  param_1[0x18] = (exception)0x0;
                    /* WARNING: Could not recover jumptable at 0x000180158116. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  std::exception::~exception(param_1);
  return;
}

