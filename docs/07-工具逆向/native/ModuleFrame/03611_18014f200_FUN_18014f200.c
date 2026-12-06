
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

short * FUN_18014f200(short *param_1)

{
  char cVar1;
  char *pcVar2;
  char *pcVar3;
  short *psVar4;
  longlong lVar5;
  undefined1 auStack_58 [32];
  char local_38 [32];
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  pcVar2 = (char *)FUN_18001c3b0(local_38);
  pcVar3 = local_38;
  lVar5 = (longlong)pcVar2 - (longlong)local_38;
  if (pcVar2 < local_38) {
    lVar5 = 0;
  }
  if (lVar5 != 0) {
    psVar4 = param_1;
    do {
      cVar1 = *pcVar3;
      pcVar3 = pcVar3 + 1;
      param_1 = psVar4 + 1;
      *psVar4 = (short)cVar1;
      psVar4 = param_1;
    } while ((longlong)pcVar3 - (longlong)local_38 != lVar5);
  }
  return param_1;
}

