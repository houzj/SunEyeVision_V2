
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001801b03b4) */
/* WARNING: Removing unreachable block (ram,0x0001801b0321) */
/* WARNING: Removing unreachable block (ram,0x0001801b0377) */
/* WARNING: Removing unreachable block (ram,0x0001801b0307) */
/* WARNING: Removing unreachable block (ram,0x0001801b03bf) */
/* WARNING: Removing unreachable block (ram,0x0001801b03db) */
/* WARNING: Removing unreachable block (ram,0x0001801b0391) */
/* WARNING: Removing unreachable block (ram,0x0001801b039c) */

ulonglong FUN_1801b0180(byte *param_1,byte *param_2)

{
  byte bVar1;
  byte *pbVar2;
  byte bVar3;
  byte *pbVar4;
  
  pbVar4 = param_2;
  if (param_1 == param_2) {
    do {
      if (*param_1 == 0) goto LAB_1801b03e8;
      if (*param_1 == 0x5c) break;
      param_1 = param_1 + 1;
      pbVar4 = pbVar4 + 1;
    } while (param_1 == pbVar4);
  }
  bVar3 = *param_1;
  while (bVar3 != 0) {
    if (bVar3 == 0x5c) {
      bVar3 = param_1[1];
      pbVar2 = param_1 + 1;
      switch(bVar3) {
      case 0:
        goto LAB_1801b03e8;
      default:
        break;
      case 0x22:
        *pbVar4 = 0x22;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x27:
        *pbVar4 = 0x27;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x30:
      case 0x31:
      case 0x32:
      case 0x33:
      case 0x34:
      case 0x35:
      case 0x36:
      case 0x37:
        bVar1 = bVar3 - 0x30;
        if ((byte)(param_1[2] - 0x30) < 8) {
          bVar1 = (bVar3 - 0x36) * '\b' + param_1[2];
          pbVar2 = param_1 + 2;
        }
        if ((byte)(pbVar2[1] - 0x30) < 8) {
          bVar1 = (bVar1 - 6) * '\b' + pbVar2[1];
          pbVar2 = pbVar2 + 1;
        }
        *pbVar4 = bVar1;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x3f:
        *pbVar4 = 0x3f;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x58:
      case 0x78:
        bVar3 = param_1[2];
        if ((((byte)(bVar3 - 0x30) < 10) || ((byte)(bVar3 + 0x9f) < 6)) ||
           ((byte)(bVar3 + 0xbf) < 6)) {
          bVar3 = 0;
          while( true ) {
            bVar1 = pbVar2[1];
            if (((9 < (byte)(bVar1 - 0x30)) && (5 < (byte)(bVar1 + 0x9f))) &&
               (5 < (byte)(bVar1 + 0xbf))) break;
            bVar1 = pbVar2[1];
            if (0x39 < bVar1) {
              bVar1 = bVar1 + 9;
            }
            bVar3 = bVar3 * '\x10' + (bVar1 & 0xf);
            pbVar2 = pbVar2 + 1;
          }
          *pbVar4 = bVar3;
          pbVar4 = pbVar4 + 1;
        }
        break;
      case 0x5c:
        *pbVar4 = 0x5c;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x61:
        *pbVar4 = 7;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x62:
        *pbVar4 = 8;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x66:
        *pbVar4 = 0xc;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x6e:
        *pbVar4 = 10;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x72:
        *pbVar4 = 0xd;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x74:
        *pbVar4 = 9;
        pbVar4 = pbVar4 + 1;
        break;
      case 0x76:
        *pbVar4 = 0xb;
        pbVar4 = pbVar4 + 1;
      }
    }
    else {
      *pbVar4 = bVar3;
      pbVar4 = pbVar4 + 1;
      pbVar2 = param_1;
    }
    param_1 = pbVar2 + 1;
    bVar3 = pbVar2[1];
  }
LAB_1801b03e8:
  *pbVar4 = 0;
  return (longlong)pbVar4 - (longlong)param_2 & 0xffffffff;
}

