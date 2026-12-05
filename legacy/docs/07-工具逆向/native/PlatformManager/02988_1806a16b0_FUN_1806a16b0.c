
undefined8 FUN_1806a16b0(longlong param_1,undefined8 param_2,longlong param_3)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  
  if (param_3 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807eaf40,&UNK_1807eaf78,0x140);
    }
    return 0xe0000001;
  }
  lVar1 = param_1 + 0x28;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar2 = (longlong *)**(longlong **)(param_1 + 0x50);
  do {
    if (plVar2 == *(longlong **)(param_1 + 0x50)) {
      uVar4 = 0xe0000001;
code_r0x0001806a1743:
      if (lVar1 != 0) {
        LeaveCriticalSection(lVar1);
      }
      return uVar4;
    }
    if (plVar2[2] == param_3) {
      *(longlong *)plVar2[1] = *plVar2;
      *(longlong *)(*plVar2 + 8) = plVar2[1];
      *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + -1;
      __3_YAXPEAX_Z();
      uVar4 = 0;
      goto code_r0x0001806a1743;
    }
    plVar2 = (longlong *)*plVar2;
  } while( true );
}

