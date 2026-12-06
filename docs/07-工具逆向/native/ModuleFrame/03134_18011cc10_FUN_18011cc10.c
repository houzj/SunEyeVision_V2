
void FUN_18011cc10(longlong param_1)

{
  undefined1 local_res8 [8];
  
  FUN_18006f0c0(param_1 + 0x40,local_res8,**(undefined8 **)(param_1 + 0x40),
                *(undefined8 **)(param_1 + 0x40));
  operator_delete(*(void **)(param_1 + 0x40));
  FUN_18006f0c0(param_1 + 0x30,local_res8,**(undefined8 **)(param_1 + 0x30),
                *(undefined8 **)(param_1 + 0x30));
  operator_delete(*(void **)(param_1 + 0x30));
  FUN_18006f0c0(param_1 + 0x20,local_res8,**(undefined8 **)(param_1 + 0x20),
                *(undefined8 **)(param_1 + 0x20));
  operator_delete(*(void **)(param_1 + 0x20));
  FUN_18006f0c0(param_1 + 0x10,local_res8,**(undefined8 **)(param_1 + 0x10),
                *(undefined8 **)(param_1 + 0x10));
                    /* WARNING: Could not recover jumptable at 0x00018011cca9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(*(void **)(param_1 + 0x10));
  return;
}

