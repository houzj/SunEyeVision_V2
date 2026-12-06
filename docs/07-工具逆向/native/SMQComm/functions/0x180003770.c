// rea decompile_all
// name: FUN_180003770
// address: 0x180003770
// body: available
// range: 0x180003770-0x180003c6f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180003770(char *param_1,char *param_2,char param_3,uint param_4,byte param_5)

{
  SOCKET s;
  ushort uVar1;
  char cVar2;
  u_short uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  char *pcVar6;
  int iVar7;
  ulonglong uVar8;
  uint uVar9;
  ulonglong uVar10;
  int iVar11;
  undefined1 auStack_138 [32];
  undefined4 local_118;
  char *local_110;
  char *local_108;
  char *local_100;
  undefined8 local_f8;
  uint local_f0;
  undefined8 local_e8;
  ushort local_d8;
  char local_d4;
  int local_d0;
  uint local_cc;
  char *local_c8;
  LPCRITICAL_SECTION local_c0;
  undefined8 local_b8;
  char local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  sockaddr local_90 [2];
  LPCRITICAL_SECTION local_70;
  sockaddr local_68 [2];
  ulonglong local_48;
  
  local_b8 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_138;
  local_d4 = param_3;
  local_cc = param_4;
  local_c8 = param_2;
  if (param_2 == (char *)0x0) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      local_118 = 0xe3;
      FUN_180002af0(uVar4,4,"[%s@%d] connect server addr is null","CMQCommBaseClient::ConnectInner")
      ;
    }
    return 2;
  }
  if (((*(longlong *)(param_1 + 0xe0) == 0) || (*(longlong *)(param_1 + 0x70) == 0)) ||
     (*(int *)(param_1 + 0x78) == 0)) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      local_100 = (char *)CONCAT44(local_100._4_4_,*(undefined4 *)(param_1 + 0x78));
      local_108 = *(char **)(param_1 + 0x70);
      local_110 = *(char **)(param_1 + 0xe0);
      local_118 = 0xe9;
      FUN_180002af0(uVar4,4,"[%s@%d] m_pIocp[%p],inter send buffer [%p] size is[%d]",
                    "CMQCommBaseClient::ConnectInner");
    }
    return 10;
  }
  local_98 = 0xf;
  uVar10 = 0;
  local_a0 = 0;
  local_b0 = '\0';
  local_d8 = 0;
  cVar2 = FUN_180031260(param_2,&local_b0);
  if (cVar2 == '\0') {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      local_118 = 0xf1;
      local_110 = param_2;
      FUN_180002af0(uVar4,4,"[%s@%d] addr format error,addr[%s]","CMQCommBaseClient::ConnectInner");
    }
    iVar7 = 2;
    goto LAB_180003bdb;
  }
  uVar8 = uVar10;
  if (*param_2 != '\0') {
    uVar8 = 0xffffffffffffffff;
    do {
      uVar8 = uVar8 + 1;
    } while (param_2[uVar8] != '\0');
  }
  FUN_180006430(param_1 + 0x110,param_2,uVar8);
  if (param_4 == 0) {
    param_4 = 100;
  }
  iVar11 = (int)param_4 / 5;
  if (param_4 != iVar11 * 5) {
    iVar11 = iVar11 + 1;
  }
  cVar2 = FUN_180002bf0(2);
  uVar1 = local_d8;
  if (cVar2 != '\0') {
    pcVar6 = &local_b0;
    if (0xf < local_98) {
      pcVar6 = (char *)CONCAT71(uStack_af,local_b0);
    }
    uVar4 = FUN_180002910();
    local_e8 = CONCAT44(local_e8._4_4_,(uint)param_5);
    local_f0 = local_cc;
    local_f8 = CONCAT44(local_f8._4_4_,iVar11);
    local_100 = (char *)CONCAT44(local_100._4_4_,(uint)uVar1);
    local_110 = (char *)CONCAT44(local_110._4_4_,*(undefined4 *)(param_1 + 0x7c));
    local_118 = 0xf8;
    local_108 = pcVar6;
    FUN_180002af0(uVar4,2,
                  "[%s@%d] mq client type[%d]---connect server[%s:%d], nLoopTimes[%d],nConnTimeout[%d],bReconFuncCall[%d]"
                  ,"CMQCommBaseClient::ConnectInner");
    param_2 = local_c8;
  }
  uVar1 = local_d8;
  local_d0 = 8;
  local_c0 = (LPCRITICAL_SECTION)(param_1 + 0x188);
  local_70 = local_c0;
  if (local_c0 != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(local_c0);
  }
  iVar7 = 8;
  if (iVar11 < 1) {
LAB_180003b27:
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_180002910();
      local_108 = *(char **)(param_1 + 0xe0);
      local_118 = 0x10d;
      local_110 = param_2;
      local_100 = param_1;
      FUN_180002af0(uVar4,4,
                    "[%s@%d] Connect server addr[%s] failed ,close socket,pIocp[%p],pClient object[%p]"
                    ,"CMQCommBaseClient::ConnectInner");
    }
    closesocket(*(SOCKET *)(param_1 + 0x10));
    param_1[0x10] = -1;
    param_1[0x11] = -1;
    param_1[0x12] = -1;
    param_1[0x13] = -1;
    param_1[0x14] = -1;
    param_1[0x15] = -1;
    param_1[0x16] = -1;
    param_1[0x17] = -1;
    if (local_d4 == '\0') {
      iVar7 = 0xe;
    }
    else {
      if (param_5 != 0) {
        LOCK();
        *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
        UNLOCK();
      }
      if (param_1[0x108] == '\0') {
        SetEvent(*(HANDLE *)(param_1 + 0x1c0));
      }
      else {
        FUN_180005220(param_1);
        iVar7 = 0xe;
      }
    }
  }
  else {
    do {
      if (param_1[0x108] == '\0') {
        cVar2 = FUN_180002bf0(2);
        uVar1 = local_d8;
        if (cVar2 != '\0') {
          pcVar6 = &local_b0;
          if (0xf < local_98) {
            pcVar6 = (char *)CONCAT71(uStack_af,local_b0);
          }
          uVar4 = FUN_180002910();
          local_108 = (char *)CONCAT44(local_108._4_4_,(uint)uVar1);
          local_118 = 0x100;
          local_110 = pcVar6;
          FUN_180002af0(uVar4,2,
                        "[%s@%d] exit connect to server[%s:%d], user call disconnect to server",
                        "CMQCommBaseClient::ConnectInner");
        }
        break;
      }
      pcVar6 = &local_b0;
      if (0xf < local_98) {
        pcVar6 = (char *)CONCAT71(uStack_af,local_b0);
      }
      local_d0 = FUN_1800052a0(param_1,pcVar6,uVar1);
      if (local_d0 == 0) goto LAB_180003a2e;
      uVar9 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar9;
    } while ((int)uVar9 < iVar11);
    iVar7 = local_d0;
    if (local_d0 != 0) goto LAB_180003b27;
LAB_180003a2e:
    if (param_5 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
    s = *(SOCKET *)(param_1 + 0x10);
    local_cc = 0x1c;
    iVar11 = getpeername(s,local_68,(int *)&local_cc);
    if (iVar11 == 0) {
      getsockname(s,local_90,(int *)&local_cc);
    }
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      uVar3 = ntohs(local_90[0].sa_data._0_2_);
      pcVar6 = *(char **)(param_1 + 0x10);
      uVar4 = FUN_180039100(local_90);
      uVar5 = FUN_180002910();
      local_e8 = *(undefined8 *)(param_1 + 0xe0);
      local_f0 = (uint)uVar3;
      local_110 = local_c8;
      local_118 = 0x136;
      local_108 = pcVar6;
      local_100 = pcVar6;
      local_f8 = uVar4;
      FUN_180002af0(uVar5,2,
                    "[%s@%d] connect to server[%s] success,socket id[%d]-[%p],local ipaddr[%s:%d],pIocp[%p]"
                    ,"CMQCommBaseClient::ConnectInner");
    }
    *(undefined4 *)(*(longlong *)(param_1 + 0xe0) + 0x28) = 0x18;
    *(char **)(*(longlong *)(param_1 + 0xe0) + 0xc0) = param_1;
    *(code **)(*(longlong *)(param_1 + 0xe0) + 200) = FUN_180002c80;
    iVar7 = local_d0;
  }
  if (local_c0 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(local_c0);
  }
LAB_180003bdb:
  if (0xf < local_98) {
    operator_delete((void *)CONCAT71(uStack_af,local_b0));
  }
  return iVar7;
}

