// rea decompile_all
// name: FUN_1800052a0
// address: 0x1800052a0
// body: available
// range: 0x1800052a0-0x180005a2f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800052a0(longlong param_1,longlong param_2,short param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  SOCKET SVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  char *pcVar9;
  longlong *plVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStackY_178 [32];
  short local_108;
  undefined2 uStack_106;
  int local_100 [2];
  int local_f8;
  longlong local_f0;
  sockaddr local_e8;
  undefined8 local_d8;
  undefined4 local_d0;
  sockaddr local_c8;
  undefined8 local_b8;
  undefined4 local_b0;
  sockaddr local_a8;
  undefined8 local_98;
  undefined4 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined4 local_70;
  char local_68 [32];
  ulonglong local_48;
  
  local_48 = DAT_18005c000 ^ (ulonglong)auStackY_178;
  _local_108 = CONCAT22(uStack_106,param_3);
  local_f0 = param_2;
  if ((param_2 == 0) || (lVar11 = 0, param_3 == 0)) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] server addr [%s] or server port[%d]",
                    "CMQCommBaseClient::ConnectToServer");
    }
    return 2;
  }
  if (*(SOCKET *)(param_1 + 0x10) != 0xffffffffffffffff) {
    closesocket(*(SOCKET *)(param_1 + 0x10));
    *(undefined8 *)(param_1 + 0x10) = 0xffffffffffffffff;
  }
  SVar6 = socket(2,1,6);
  *(SOCKET *)(param_1 + 0x10) = SVar6;
  if (SVar6 == 0xffffffffffffffff) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 == '\0') {
      return 7;
    }
    GetLastError();
    uVar7 = FUN_180002910();
    FUN_180002af0(uVar7,4,"[%s@%d] Create Socket fail, errCode<%d>",
                  "CMQCommBaseClient::ConnectToServer");
    return 7;
  }
  local_100[0] = 1;
  iVar4 = setsockopt(SVar6,0xffff,4,(char *)local_100,4);
  if (iVar4 != 0) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 == '\0') {
      return 7;
    }
    GetLastError();
    uVar7 = FUN_180002910();
    FUN_180002af0(uVar7,4,"[%s@%d] HPR_SetReuseAddr fail, errCode<%d>",
                  "CMQCommBaseClient::ConnectToServer");
    return 7;
  }
  if (*(longlong *)(param_1 + 0x150) != 0) {
    plVar10 = (longlong *)(param_1 + 0x140);
    local_a8.sa_family = 0;
    local_a8.sa_data[0] = '\0';
    local_a8.sa_data[1] = '\0';
    local_a8.sa_data[2] = '\0';
    local_a8.sa_data[3] = '\0';
    local_a8.sa_data[4] = '\0';
    local_a8.sa_data[5] = '\0';
    local_a8.sa_data[6] = '\0';
    local_a8.sa_data[7] = '\0';
    local_a8.sa_data[8] = '\0';
    local_a8.sa_data[9] = '\0';
    local_a8.sa_data[10] = '\0';
    local_a8.sa_data[0xb] = '\0';
    local_a8.sa_data[0xc] = '\0';
    local_a8.sa_data[0xd] = '\0';
    local_98 = 0;
    local_90 = 0;
    if (0xf < *(ulonglong *)(param_1 + 0x158)) {
      plVar10 = (longlong *)*plVar10;
    }
    iVar4 = FUN_180039010(plVar10,*(undefined2 *)(param_1 + 0x13e),&local_a8);
    if (iVar4 != 0) {
      cVar3 = FUN_180002bf0(4);
      if (cVar3 == '\0') {
        return 7;
      }
      GetLastError();
      uVar7 = FUN_180002910();
      goto LAB_180005570;
    }
    iVar4 = 0x10;
    if (local_a8.sa_family != 2) {
      iVar4 = 0x1c;
    }
    iVar4 = bind(*(SOCKET *)(param_1 + 0x10),&local_a8,iVar4);
    if (iVar4 != 0) {
      cVar3 = FUN_180002bf0(4);
      if (cVar3 == '\0') {
        return 7;
      }
      GetLastError();
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] HPR_Bind local addr fail, Addr<%s:%d>, errCode<%d>",
                    "CMQCommBaseClient::ConnectToServer");
      return 7;
    }
  }
  local_88 = 0;
  local_80 = 0;
  local_78 = 0;
  local_70 = 0;
  iVar4 = FUN_180039010(param_2,param_3,&local_88);
  if (iVar4 == 0) {
    cVar3 = FUN_180002bf0(1);
    if (cVar3 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,1,"[%s@%d] HPR_MakeAddrByString  Server Addr<%s:%d>,m_hSocketHandle[%d]",
                    "CMQCommBaseClient::ConnectToServer");
    }
    iVar4 = FUN_180038180(*(undefined8 *)(param_1 + 0x10),&local_88);
    puVar1 = (undefined8 *)(param_1 + 0x160);
    local_e8.sa_family = 0;
    local_e8.sa_data[0] = '\0';
    local_e8.sa_data[1] = '\0';
    local_e8.sa_data[2] = '\0';
    local_e8.sa_data[3] = '\0';
    local_e8.sa_data[4] = '\0';
    local_e8.sa_data[5] = '\0';
    local_e8.sa_data[6] = '\0';
    local_e8.sa_data[7] = '\0';
    local_e8.sa_data[8] = '\0';
    local_e8.sa_data[9] = '\0';
    local_e8.sa_data[10] = '\0';
    local_e8.sa_data[0xb] = '\0';
    local_e8.sa_data[0xc] = '\0';
    local_e8.sa_data[0xd] = '\0';
    local_d8 = 0;
    local_d0 = 0;
    local_c8.sa_family = 0;
    local_c8.sa_data[0] = '\0';
    local_c8.sa_data[1] = '\0';
    local_c8.sa_data[2] = '\0';
    local_c8.sa_data[3] = '\0';
    local_c8.sa_data[4] = '\0';
    local_c8.sa_data[5] = '\0';
    local_c8.sa_data[6] = '\0';
    local_c8.sa_data[7] = '\0';
    local_c8.sa_data[8] = '\0';
    local_c8.sa_data[9] = '\0';
    local_c8.sa_data[10] = '\0';
    local_c8.sa_data[0xb] = '\0';
    local_c8.sa_data[0xc] = '\0';
    local_c8.sa_data[0xd] = '\0';
    local_b8 = 0;
    local_b0 = 0;
    *(undefined8 *)(param_1 + 0x170) = 0;
    puVar8 = puVar1;
    if (0xf < *(ulonglong *)(param_1 + 0x178)) {
      puVar8 = (undefined8 *)*puVar1;
    }
    *(undefined1 *)puVar8 = 0;
    SVar6 = *(SOCKET *)(param_1 + 0x10);
    local_100[0] = 0x1c;
    local_f8 = iVar4;
    iVar5 = getpeername(SVar6,&local_c8,local_100);
    if (iVar5 == 0) {
      getsockname(SVar6,&local_e8,local_100);
    }
    pcVar9 = (char *)FUN_180039100(&local_e8);
    lVar12 = lVar11;
    if (*pcVar9 != '\0') {
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (pcVar9[lVar12] != '\0');
    }
    FUN_180006430(puVar1,pcVar9,lVar12);
    ntohs(local_e8.sa_data._0_2_);
    local_68[1] = '\0';
    local_68[2] = '\0';
    local_68[3] = '\0';
    local_68[4] = '\0';
    local_68[5] = '\0';
    local_68[6] = '\0';
    local_68[7] = '\0';
    local_68[8] = '\0';
    local_68[9] = '\0';
    local_68[10] = '\0';
    local_68[0xb] = '\0';
    local_68[0xc] = '\0';
    local_68[0xd] = '\0';
    local_68[0xe] = '\0';
    local_68[0xf] = '\0';
    local_68[0x10] = '\0';
    local_68[0x11] = '\0';
    local_68[0x12] = '\0';
    local_68[0x13] = '\0';
    local_68[0x14] = '\0';
    local_68[0x15] = '\0';
    local_68[0x16] = '\0';
    local_68[0x17] = '\0';
    local_68[0x18] = '\0';
    local_68[0x19] = '\0';
    local_68[0x1a] = '\0';
    local_68[0x1b] = '\0';
    local_68[0x1c] = '\0';
    local_68[0x1d] = '\0';
    local_68[0x1e] = '\0';
    local_68[0x1f] = 0;
    local_68[0] = '\0';
    sprintf_s(local_68,0x1f,"%d");
    if (local_68[0] != '\0') {
      lVar12 = -1;
      do {
        lVar11 = lVar12 + 1;
        lVar2 = lVar12 + 1;
        lVar12 = lVar11;
      } while (local_68[lVar2] != '\0');
    }
    FUN_180006240(puVar1,local_68,lVar11);
    if (iVar4 != 0) {
      cVar3 = FUN_180002bf0(3);
      if (cVar3 != '\0') {
        ntohs(local_c8.sa_data._0_2_);
        ntohs(local_e8.sa_data._0_2_);
        GetLastError();
        FUN_180039100(&local_c8);
        FUN_180039100(&local_e8);
        uVar7 = FUN_180002910();
        iVar4 = local_f8;
        FUN_180002af0(uVar7,3,
                      "[%s@%d] connect to server [%s:%d] failed[%d],m_hSocketHandle[%p],error[%d],Local addr info[%s:%d], Server Addr info[%s:%d]"
                      ,"CMQCommBaseClient::ConnectToServer");
        return iVar4;
      }
      return iVar4;
    }
    FUN_180038390(*(undefined8 *)(param_1 + 0x10));
    cVar3 = FUN_180002bf0(2);
    if (cVar3 != '\0') {
      ntohs(local_c8.sa_data._0_2_);
      ntohs(local_e8.sa_data._0_2_);
      FUN_180039100(&local_c8);
      FUN_180039100(&local_e8);
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,2,
                    "[%s@%d] connect to server succ[%s:%d], Local addr info[%s:%d], Server Addr info[%s:%d], m_hSocketHandle[%d]"
                    ,"CMQCommBaseClient::ConnectToServer");
    }
    _local_108 = CONCAT22(*(undefined2 *)(param_1 + 0x80),1);
    iVar4 = setsockopt(*(SOCKET *)(param_1 + 0x10),0xffff,0x80,(char *)&local_108,4);
    if ((iVar4 != 0) && (cVar3 = FUN_180002bf0(3), cVar3 != '\0')) {
      GetLastError();
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,3,"[%s@%d] Set linger on failed,sockethanle[%p],time[%d],error[%d]",
                    "CMQCommBaseClient::ConnectToServer");
    }
    iVar4 = FUN_1800382f0(*(undefined8 *)(param_1 + 0x10));
    if (iVar4 != 0) {
      cVar3 = FUN_180002bf0(4);
      if (cVar3 != '\0') {
        GetLastError();
        uVar7 = FUN_180002910();
        FUN_180002af0(uVar7,4,"[%s@%d] HPR_SetBuffSize fail, errCode<%d>",
                      "CMQCommBaseClient::ConnectToServer");
      }
      return 7;
    }
    FUN_18002ba70(*(undefined8 *)(param_1 + 0xe0));
    iVar4 = FUN_18002b540(*(undefined8 *)(param_1 + 0xe0),*(undefined8 *)(param_1 + 0x10));
    if (iVar4 == 0) {
      return 0;
    }
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] Open Fail, m_cIocpTcp Open Fail, socketFd:%d",
                    "CMQCommBaseClient::ConnectToServer");
      return iVar4;
    }
    return iVar4;
  }
  cVar3 = FUN_180002bf0(4);
  if (cVar3 == '\0') {
    return 7;
  }
  GetLastError();
  uVar7 = FUN_180002910();
LAB_180005570:
  FUN_180002af0(uVar7,4,"[%s@%d] HPR_MakeAddrByString fail, Addr<%s:%d>, errCode<%d>",
                "CMQCommBaseClient::ConnectToServer");
  return 7;
}

