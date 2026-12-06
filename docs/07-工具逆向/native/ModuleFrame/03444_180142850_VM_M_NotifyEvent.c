
undefined8 VM_M_NotifyEvent(undefined4 param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
                    /* 0x142850  151  VM_M_NotifyEvent */
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,2,"[%s@%d] Notify event type=%d","VM_M_NotifyEvent",1999,param_1);
  }
  FUN_18003bcf0(param_1,param_2);
  return 0;
}

