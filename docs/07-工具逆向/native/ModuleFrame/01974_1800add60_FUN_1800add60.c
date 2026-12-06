
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800add60(undefined8 param_1,int *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  int iVar4;
  int *piVar5;
  
  if (param_2 != (int *)0x0) {
    iVar4 = 0;
    if (0 < *param_2) {
      do {
        piVar5 = param_2 + (longlong)iVar4 * 0x161 + 1;
        iVar2 = FUN_1800ad890(param_1,piVar5,piVar5 + 0x41,0x400);
        cVar1 = FUN_18001dbc0(2);
        if (cVar1 != '\0') {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2240 = 0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            DAT_1802b2238 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Set %s = %s","CLoopNode::LoadModuleData",0x1b8,
                        piVar5,piVar5 + 0x41);
        }
        if ((iVar2 != 0) && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
          uVar3 = FUN_18001db50();
          FUN_180015b40(uVar3,4,"[%s@%d] Error occurred, param name=%s","CLoopNode::LoadModuleData",
                        0x1bb,piVar5);
        }
        iVar4 = iVar4 + 1;
      } while (iVar4 < *param_2);
    }
    return 0;
  }
  return 0xe0000001;
}

