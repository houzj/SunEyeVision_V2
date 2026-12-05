
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800903d4(char *param_1,undefined1 *param_2)

{
  int iVar1;
  longlong lVar2;
  char cVar3;
  longlong lVar4;
  undefined1 auStack_48 [32];
  char cStack_28;
  ulonglong uStack_27;
  undefined4 uStack_1f;
  undefined2 uStack_1b;
  undefined1 uStack_19;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uStack_27 = 0;
  uStack_1f = 0;
  uStack_1b = 0;
  uStack_19 = 0;
  *param_2 = 0;
  cStack_28 = '\0';
  iVar1 = func_0x00018074668e();
  lVar4 = (longlong)iVar1;
  if (0 < iVar1) {
    do {
      cVar3 = *param_1;
      if ((((cVar3 < 'a') || ('z' < cVar3)) && ((cVar3 < 'A' || ('Z' < cVar3)))) &&
         ((cVar3 < '0' || ('9' < cVar3)))) {
        iVar1 = func_0x00018009037c();
        if (iVar1 == 0) goto code_r0x000180090448;
        lVar2 = func_0x00018009039c();
        if (lVar2 == 0) {
          func_0x000180746616(&cStack_28,&UNK_1807c437c,(int)cVar3);
        }
        else {
          func_0x0001807466a6(&cStack_28,lVar2);
        }
      }
      else {
code_r0x000180090448:
        cStack_28 = cVar3;
        uStack_27 = uStack_27 & 0xffffffffffffff00;
      }
      func_0x0001807466ca(param_2,&cStack_28);
      param_1 = param_1 + 1;
      lVar4 = lVar4 + -1;
    } while (lVar4 != 0);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

