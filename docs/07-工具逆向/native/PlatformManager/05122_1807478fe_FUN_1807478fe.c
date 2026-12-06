
void FUN_1807478fe(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0xb0) & 1) != 0) {
    *(uint *)(param_2 + 0xb0) = *(uint *)(param_2 + 0xb0) & 0xfffffffe;
    __1_Locinfo_std__QEAA_XZ(param_2 + 0x28);
  }
  return;
}

