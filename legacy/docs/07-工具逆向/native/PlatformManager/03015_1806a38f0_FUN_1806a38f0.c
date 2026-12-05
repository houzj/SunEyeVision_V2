
undefined8 FUN_1806a38f0(longlong param_1,int param_2)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807eb3c8,&UNK_1807eb3a0,0xab,*(undefined4 *)(param_1 + 0x1a0),
                  param_2);
  }
  lVar1 = param_1 + 0x238;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar2 = (longlong *)**(longlong **)(param_1 + 0x228);
  do {
    if (plVar2 == *(longlong **)(param_1 + 0x228)) {
code_r0x0001806a39a1:
      if (lVar1 != 0) {
        LeaveCriticalSection(lVar1);
      }
      return 0;
    }
    if (param_2 == (int)plVar2[2]) {
      *(longlong *)plVar2[1] = *plVar2;
      *(longlong *)(*plVar2 + 8) = plVar2[1];
      *(longlong *)(param_1 + 0x230) = *(longlong *)(param_1 + 0x230) + -1;
      __3_YAXPEAX_Z();
      goto code_r0x0001806a39a1;
    }
    plVar2 = (longlong *)*plVar2;
  } while( true );
}

