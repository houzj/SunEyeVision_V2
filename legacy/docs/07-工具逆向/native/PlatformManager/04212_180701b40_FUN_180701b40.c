
/* WARNING: Removing unreachable block (ram,0x000180701d74) */
/* WARNING: Removing unreachable block (ram,0x000180701ce1) */
/* WARNING: Removing unreachable block (ram,0x000180701d37) */
/* WARNING: Removing unreachable block (ram,0x000180701cc7) */
/* WARNING: Removing unreachable block (ram,0x000180701d7f) */
/* WARNING: Removing unreachable block (ram,0x000180701d9b) */
/* WARNING: Removing unreachable block (ram,0x000180701d51) */
/* WARNING: Removing unreachable block (ram,0x000180701d5c) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180701b40(byte *param_1,byte *param_2)

{
  byte bVar1;
  byte *pbVar2;
  byte bVar3;
  undefined1 auStack_198 [32];
  undefined4 uStack_178;
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  uStack_178 = 0;
  if (param_1 == param_2) {
    do {
      if (*param_1 == 0) goto code_r0x000180701da8;
      if (*param_1 == 0x5c) break;
      param_1 = param_1 + 1;
      param_2 = param_2 + 1;
    } while (param_1 == param_2);
  }
  bVar3 = *param_1;
  while (bVar3 != 0) {
    if (bVar3 == 0x5c) {
      bVar3 = param_1[1];
      pbVar2 = param_1 + 1;
      switch(bVar3) {
      case 0:
        goto code_r0x000180701da8;
      default:
        break;
      case 0x22:
        *param_2 = 0x22;
        param_2 = param_2 + 1;
        break;
      case 0x27:
        *param_2 = 0x27;
        param_2 = param_2 + 1;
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
        *param_2 = bVar1;
        param_2 = param_2 + 1;
        break;
      case 0x3f:
        *param_2 = 0x3f;
        param_2 = param_2 + 1;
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
          *param_2 = bVar3;
          param_2 = param_2 + 1;
        }
        break;
      case 0x5c:
        *param_2 = 0x5c;
        param_2 = param_2 + 1;
        break;
      case 0x61:
        *param_2 = 7;
        param_2 = param_2 + 1;
        break;
      case 0x62:
        *param_2 = 8;
        param_2 = param_2 + 1;
        break;
      case 0x66:
        *param_2 = 0xc;
        param_2 = param_2 + 1;
        break;
      case 0x6e:
        *param_2 = 10;
        param_2 = param_2 + 1;
        break;
      case 0x72:
        *param_2 = 0xd;
        param_2 = param_2 + 1;
        break;
      case 0x74:
        *param_2 = 9;
        param_2 = param_2 + 1;
        break;
      case 0x76:
        *param_2 = 0xb;
        param_2 = param_2 + 1;
      }
    }
    else {
      *param_2 = bVar3;
      param_2 = param_2 + 1;
      pbVar2 = param_1;
    }
    param_1 = pbVar2 + 1;
    bVar3 = pbVar2[1];
  }
code_r0x000180701da8:
  *param_2 = 0;
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_198);
  return;
}

