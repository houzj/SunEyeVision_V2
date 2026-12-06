
void FUN_18072eaa0(longlong *param_1)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plStackX_8;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  plStackX_8 = param_1;
  if ((param_1[2] == 0) && (plVar4 = *(longlong **)*param_1, plVar4 != (longlong *)*param_1)) {
    do {
      FUN_180730340(plVar4 + 5);
      if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar4[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          plVar4 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar2 + 0x19);
            plVar4 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar1 = *(char *)(plVar4[1] + 0x19);
          plVar3 = (longlong *)plVar4[1];
          plVar2 = plVar4;
          while ((plVar4 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar4[2]))) {
            cVar1 = *(char *)(plVar4[1] + 0x19);
            plVar3 = (longlong *)plVar4[1];
            plVar2 = plVar4;
          }
        }
      }
    } while (plVar4 != (longlong *)*param_1);
  }
  FUN_180727b40(param_1,&plStackX_8,*(undefined8 *)*param_1,(undefined8 *)*param_1,uVar5);
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(*param_1);
  return;
}

