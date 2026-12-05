
int FUN_18062dbe0(undefined8 param_1,longlong param_2,undefined8 param_3,longlong *param_4,
                 longlong param_5,longlong param_6,longlong *param_7)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    lVar6 = *(longlong *)(*param_4 + 0x10);
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807e2550,&UNK_1807e25a0,0x1984,param_2 + 1 + lVar6);
  }
  puVar5 = (undefined8 *)(*param_4 + 0x20);
  if (0xf < *(ulonglong *)(*param_4 + 0x38)) {
    puVar5 = (undefined8 *)*puVar5;
  }
  iVar2 = atoi(puVar5);
  if (iVar2 == 1) {
    iVar2 = FUN_18062dec0(param_1);
code_r0x00018062dcbc:
    if (iVar2 == 0) {
      _snprintf(param_5,param_6 + -1,&UNK_1807d7774);
      goto code_r0x00018062dd4a;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807e25a0,0x199f,&UNK_1807e25c8);
    }
  }
  else {
    if (iVar2 == 2) {
      iVar2 = FUN_18062dd80(param_1);
      goto code_r0x00018062dcbc;
    }
    if (iVar2 == 3) {
      puVar5 = (undefined8 *)(*param_4 + 0x40);
      if (0xf < *(ulonglong *)(*param_4 + 0x58)) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar3 = atoi(puVar5);
      puVar5 = (undefined8 *)(*param_4 + 0x60);
      if (0xf < *(ulonglong *)(*param_4 + 0x78)) {
        puVar5 = (undefined8 *)*puVar5;
      }
      iVar2 = atoi(puVar5);
      iVar2 = FUN_18062dfa0(param_1,uVar3,iVar2 == 1);
      goto code_r0x00018062dcbc;
    }
    iVar2 = -0x1ffffff9;
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar2);
code_r0x00018062dd4a:
  lVar6 = -1;
  do {
    lVar6 = lVar6 + 1;
  } while (*(char *)(param_5 + lVar6) != '\0');
  *param_7 = lVar6;
  return iVar2;
}

