
void FUN_180002d90(longlong *param_1,longlong *param_2)

{
  if (param_2 != param_1) {
    (**(code **)(*param_1 + 0x30))();
    (**(code **)(*param_1 + 0x88))(param_1,param_2);
  }
  return;
}

