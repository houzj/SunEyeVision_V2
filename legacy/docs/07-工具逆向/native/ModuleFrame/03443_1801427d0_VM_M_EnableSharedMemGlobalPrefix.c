
undefined8 VM_M_EnableSharedMemGlobalPrefix(char param_1)

{
  char cVar1;
  undefined8 uVar2;
  char *pcVar3;
  
                    /* 0x1427d0  75  VM_M_EnableSharedMemGlobalPrefix */
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    pcVar3 = "not enabled";
    if (param_1 != '\0') {
      pcVar3 = "enabled";
    }
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,2,"[%s@%d] Shared memory global preifx is %s",
                  "VM_M_EnableSharedMemGlobalPrefix",0x7c7,pcVar3);
  }
  DAT_1802a66c0 = param_1;
  return 0;
}

