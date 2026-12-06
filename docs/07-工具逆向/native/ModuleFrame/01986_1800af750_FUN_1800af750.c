
undefined8 FUN_1800af750(longlong param_1)

{
  char cVar1;
  undefined4 *puVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined1 local_18 [16];
  
  if (param_1 != 0) {
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      puVar2 = (undefined4 *)FUN_1801e5980(local_18);
      local_28 = *puVar2;
      uStack_24 = puVar2[1];
      uStack_20 = puVar2[2];
      uStack_1c = puVar2[3];
      uVar3 = FUN_1801e4340(&local_28);
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,1,"[%s@%d] Free unbusy memory thread, tid=%llu","FreeUnbusyMemoryThread",
                    0xc,uVar3);
    }
    FUN_1800b07b0(param_1);
  }
  return 0;
}

