
void FUN_18002ca60(short *param_1)

{
  short sVar1;
  
  sVar1 = *param_1;
  if (sVar1 < 0x202) {
    if (sVar1 == 0x201) {
                    /* WARNING: Could not recover jumptable at 0x00018002cadb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 4) + 0x20))(param_1 + 4);
      return;
    }
    if (sVar1 == 6) {
                    /* WARNING: Could not recover jumptable at 0x00018002cacb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 0x168) + 0x20))();
      return;
    }
    if (sVar1 == 0xbd) {
                    /* WARNING: Could not recover jumptable at 0x00018002cab9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 200) + 0x20))();
      return;
    }
    if (sVar1 == 0xbe) {
                    /* WARNING: Could not recover jumptable at 0x00018002caa7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 0x8c) + 0x20))();
      return;
    }
    if (sVar1 == 0xfd) {
                    /* WARNING: Could not recover jumptable at 0x00018002ca95. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 0x5c) + 0x20))();
      return;
    }
  }
  else {
    if (sVar1 == 0x203) {
                    /* WARNING: Could not recover jumptable at 0x00018002cb28. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 0x104) + 0x20))();
      return;
    }
    if (sVar1 == 0x205) {
                    /* WARNING: Could not recover jumptable at 0x00018002cb16. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 0x30) + 0x20))(param_1 + 0x30);
      return;
    }
    if (sVar1 == 0x27e) {
                    /* WARNING: Could not recover jumptable at 0x00018002cb06. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(*(longlong *)(param_1 + 0x138) + 0x20))();
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  abort();
}

